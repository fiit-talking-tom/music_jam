import { z } from "zod";

export const authSchema = z.object({
  username: z.string()
    .trim()
    .min(1, "Введите никнейм")
    .max(50, "Максимум 50 символов"),

  email: z.string()
    .trim()
    .min(1, "Введите почту")
    .email("Некорректный формат почты")
    .max(100, "Максимум 100 символов"),

  password: z.string()
    .min(1, "Введите пароль")
    .min(8, "Пароль должен содержать минимум 8 символов")
    .max(100, "Максимум 100 символов"),

  isPrivacyPolicyAccepted: z.literal(true, {
    error: "Необходимо согласие на обработку персональных данных",
  }),
})

export type AuthRequest = z.infer<typeof authSchema>;

export const loginSchema = z.object({
  email: z.string(),
  password: z.string(),
})

export type Role = 'host' | 'player' | 'viewer';

export type CheckRoleResponse = {
  role: Role;
  teamId: string | null;
  teamName: string | null;
}

export type LoginRequest = z.infer<typeof loginSchema>;