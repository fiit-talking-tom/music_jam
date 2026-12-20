import { PackCard, usePackCardList } from "@/entities/pack";
import styles from "./PackCardList.module.css";
import { useEffect, useState } from "react";
import { useNavigate } from "react-router";
import { Button } from "@/shared/ui/Button/Button.tsx";
import { useStartGame } from "@/features/start-game/model/useStartGame.ts";
import { DeleteButton } from "@/features/pack/ui/DeleteButton/DeleteButton";
import { useDeletePack } from "@/features/pack";
import { useActiveGame } from "@/entities/game";
import toast from "react-hot-toast";
import { useCheckPackIsFull } from "@/features/pack/api/useCheckPackIsFull.ts";

const PAGE_SIZE = 12;

const PackCardList = () => {
  const [page, setPage] = useState(0);
  const navigate = useNavigate();
  const { data : packCardList } = usePackCardList({ skip: page * PAGE_SIZE, take: PAGE_SIZE });
  const create = useStartGame();
  const deletePack = useDeletePack();
  const checkPack = useCheckPackIsFull();
  const { data : activeGame } = useActiveGame();

  useEffect(() => {
    if (packCardList && packCardList.length === 0 && page > 0) setPage((p) => p - 1);
  }, [packCardList, page]);

  const handleGameButtonClick = async (packId: string) => {
    if (activeGame?.packId === packId) {
      const screen = activeGame.gameStatus === "pending" ? "waiting-room" : "playing";
      navigate(`/games/${activeGame.gameId}/${screen}`);
      return;
    }

    const isFull = await checkPack.mutateAsync(packId);

    if (!isFull) {
      toast.error("В паке есть пустые клетки");
      return;
    }
    const { gameId } = await create.mutateAsync({ packId });
    navigate(`/games/${gameId}/waiting-room`);
  };

  const items = packCardList ?? []

  return (
    <div className={styles.wrapper}>
      {items.length === 0
      ? (
          <div className={styles.emptyListPacks}>
            <div className={styles.emptyTitle}>У вас пока нет паков</div>
          </div>
        )
      : (
          <ul className={styles.packList}>
            {items.map((pack) => {
              const isActivePack = activeGame?.packId === pack.packId;
              const isStartBlocked = !isActivePack && (activeGame !== null || create.isPending);
              return (
                <PackCard
                  key={pack.packId}
                  pack={pack}
                  onClick={() => navigate(`/packs/${pack.packId}`)}
                  deleteButton={
                    <DeleteButton
                      isRound={true}
                      ariaLabel="Удалить пак"
                      title="Удалить пак?"
                      description={`Пак «${pack.name}» будет удалён без возможности восстановления.`}
                      onDelete={() => deletePack.mutateAsync(pack.packId)}
                    />
                  }
                  startButton={
                    <Button
                      text={isActivePack ? "Вернуться в игру" : "Запустить"}
                      disabled={isStartBlocked}
                      onClick={() => handleGameButtonClick(pack.packId)}
                    />
                  }
                />
              )
            })}
          </ul>
        )}
      <button
        className={styles.createPack}
        aria-label="Создать пак"
        onClick={() => navigate(`/packs/${crypto.randomUUID()}`)}
      >
        +
      </button>
    </div>
  );
};

export default PackCardList;