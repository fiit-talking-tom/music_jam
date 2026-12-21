import { useEffect, useRef, useState, type KeyboardEvent } from "react";
import s from "./RequestedSelect.module.css";
import { useSaveRequestedItems } from "@/features/question/api/useSaveRequestedItems.ts";
import { useRequestedItems } from "@/entities/question";

type Props = { value: string; onChange: (value: string) => void };

const same = (a: string, b: string) => a.toLowerCase() === b.toLowerCase();

export const RequestedSelect = ({ value, onChange }: Props) => {
  const { data: items = [], isSuccess, isError } = useRequestedItems();
  const save = useSaveRequestedItems();

  const [open, setOpen] = useState(false);
  const [query, setQuery] = useState("");
  const [menu, setMenu] = useState<string | null>(null);
  const [draft, setDraft] = useState("");
  const [dragged, setDragged] = useState<string | null>(null);
  const root = useRef<HTMLDivElement>(null);

  const text = query.trim();
  const visible = items.filter((i) => i.value.toLowerCase().includes(text.toLowerCase()));
  const exact = items.find((i) => same(i.value, text));

  const close = () => {
    setOpen(false);
    setMenu(null);
    setQuery("");
  };

  useEffect(() => {
    const onDown = (e: PointerEvent) => {
      if (root.current?.contains(e.target as Node)) return;
      const active = document.activeElement as HTMLElement | null;
      if (root.current?.contains(active)) active?.blur();
      close();
    };
    document.addEventListener("pointerdown", onDown);
    return () => document.removeEventListener("pointerdown", onDown);
  }, []);

  const select = (next: string) => {
    onChange(next);
    close();
  };

  const create = () => {
    if (!text || !isSuccess) return;
    if (!exact) save.mutate([...items, { value: text }]);
    select(exact?.value ?? text);
  };

  const rename = () => {
    const next = draft.trim();
    if (!menu || !next || next === menu) return;
    if (items.some((i) => i.value !== menu && same(i.value, next))) return;
    save.mutate(items.map((i) => (i.value === menu ? { value: next } : i)));
    if (value === menu) onChange(next);
    setMenu(next);
  };

  const remove = () => {
    save.mutate(items.filter((i) => i.value !== menu));
    if (value === menu) onChange("");
    setMenu(null);
  };

  const drop = (target: string) => {
    const from = items.findIndex((i) => i.value === dragged);
    const to = items.findIndex((i) => i.value === target);
    setDragged(null);
    if (from < 0 || to < 0 || from === to) return;
    const next = [...items];
    next.splice(to, 0, ...next.splice(from, 1));
    save.mutate(next);
  };

  const onEnter = (action: () => void) => (e: KeyboardEvent) => {
    if (e.key !== "Enter") return;
    e.preventDefault();
    action();
  };

  return (
    <div
      ref={root}
      className={s.root}
      onKeyDown={(e) => e.key === "Escape" && close()}
      onBlur={(e) => {
        if (e.relatedTarget && !e.currentTarget.contains(e.relatedTarget)) close();
      }}
    >
      <div
        className={s.control}
        onClick={() => setOpen(true)}
        onDragOver={(e) => dragged && e.preventDefault()}
        onDrop={(e) => {
          e.preventDefault();
          if (dragged) select(dragged);
          setDragged(null);
        }}
      >
        <input
          id="q-requested"
          className={s.input}
          autoComplete="off"
          value={value}
          placeholder="Что нужно назвать"
          onFocus={() => setOpen(true)}
          onChange={(e) => {
            onChange(e.target.value);
            setQuery(e.target.value);
            setOpen(true);
            setMenu(null);
          }}
          onKeyDown={onEnter(create)}
        />
      </div>

      {open && (
        <div className={s.dropdown}>
          <div className={s.hint}>
            {isError
              ?
                "Не удалось загрузить варианты"
              : !isSuccess
                ?
                  "Загрузка…"
                :
                  "Выберите или создайте вариант"
            }
          </div>
          {save.isError && <div className={s.hint} role="alert">Не сохранилось, попробуйте ещё раз</div>}
          <ul className={s.list}>
            {visible.map((item) => (
              <li
                key={item.value}
                className={s.row}
                draggable
                onDragStart={(e) => {
                  e.dataTransfer.setData("text/plain", item.value);
                  setDragged(item.value);
                  setMenu(null);
                }}
                onDragEnd={() => setDragged(null)}
                onDragOver={(e) => dragged && e.preventDefault()}
                onDrop={(e) => {
                  e.preventDefault();
                  drop(item.value);
                }}
              >
                <span className={s.handle}>⠿</span>
                <div
                  role="button"
                  tabIndex={0}
                  className={s.option}
                  onClick={() => select(item.value)}
                  onKeyDown={onEnter(() => select(item.value))}
                >
                  <span className={s.chip}>{item.value}</span>
                </div>
                <button
                  type="button"
                  className={s.more}
                  aria-label={`Изменить «${item.value}»`}
                  onClick={() => {
                    setMenu(item.value);
                    setDraft(item.value);
                  }}
                >
                  ⋯
                </button>
              </li>
            ))}
          </ul>
          {isSuccess && text && !exact && (
            <button type="button" className={s.action} onClick={create}>
              Создать <span className={s.chip}>{text}</span>
            </button>
          )}

          {menu && (
            <div className={s.menu}>
              <input
                autoFocus
                className={s.rename}
                aria-label="Название варианта"
                value={draft}
                onChange={(e) => setDraft(e.target.value)}
                onKeyDown={onEnter(rename)}
                onBlur={rename}
              />
              <button
                type="button"
                className={`${s.action} ${s.danger}`}
                onMouseDown={(e) => e.preventDefault()}
                onClick={remove}
              >
                Удалить
              </button>
            </div>
          )}
        </div>
      )}
    </div>
  );
};