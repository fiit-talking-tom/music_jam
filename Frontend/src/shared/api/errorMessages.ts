const messages: Record<string, string> = {
  // Авторизация
  UserNotFound: 'Пользователь не найден',
  WeakPassword: 'Слишком простой пароль',
  SameEmailAlreadyExists: 'Пользователь с такой почтой уже есть',
  InvalidPassword: 'Неверный пароль',

  // Паки
  DuplicateCell: 'Что-то не то с некоторыми ячейками',
  QuestionNotFound: 'Поле должно быть прямоугольным, без пустых клеток',
  EmptyPackName: 'Введите название пака',

  // Вопросы
  InvalidTrackType: 'Недопустимый тип трека',
  InvalidTrack: 'Не удалось загрузить файл, возможно он слишком большой',
  CannotLoadTrack: 'Не удалось получить файл',
  InUse: 'Вопрос используется, его нельзя удалить',

  // Игры
  GameNotFound: 'Игра не найдена',

  // Invite
  InviteNotFound: 'Приглашение не найдено',
  InvalidCode: 'Неверный код',
  InvalidLink: 'Недействительная ссылка',

  // WaitingRoom (Hub)
  EmptyName: 'Введите название команды',
  LongName: 'Слишком длинное название команды',
  AlreadyInRoom: 'Вы уже в комнате',
  NameTaken: 'Это название уже занято',
  NotYourTeam: 'Нельзя выходить за чужую команду',
  GameAlreadyStarted: 'Игра уже началась',
  InvalidRole: 'Недопустимая роль',
  NotHost: 'Вы не хост этой игры',

  NotFound: 'Не найдено',
};

export function getErrorMessage(e: unknown): string {
  const code = (e as any)?.response?.data?.message ?? (e as any)?.message;
  console.log((e as any)?.response?.data);
  console.log("Код", code)
  return messages[code] ?? 'Что-то пошло не так';
}

export const isNotFound = (e: unknown) => (e as any)?.response?.status === 404;