import styles from "./RegisterForm.module.css";
import { useForm } from "react-hook-form";
import { zodResolver } from "@hookform/resolvers/zod";
import { type AuthRequest, authSchema, useRegister } from "@/features/auth";
import { useState } from "react";
import bgDesktop from "@/shared/assets/RegistrationBG.svg";
import bgMobile from "@/shared/assets/RegistrationBGMobile.svg";
import { useNavigate } from "react-router";
import { EyeIcon, LockIcon, MailIcon, UserIcon } from "@/shared/assets/AuthIcons";
import { z } from "zod";

const registerSchema = authSchema
  .extend({
    confirmPassword: z.string()
      .min(1, "Повторите пароль"),
  })
  .and(z.object({ confirmPassword: z.string() }))
  .refine((d) => d.password === d.confirmPassword, {
    message: "Пароли не совпадают",
    path: ["confirmPassword"],
  });

type RegisterFormValues = AuthRequest & { confirmPassword: string };

const RegisterForm = () => {
  const navigate = useNavigate();
  const [showPassword, setShowPassword] = useState(false);
  const [showConfirm, setShowConfirm] = useState(false);

  const {
    register,
    handleSubmit,
    formState: { errors, isValid },
  } = useForm<RegisterFormValues>({
    resolver: zodResolver(registerSchema),
    mode: "onChange",
  });

  const { mutate, isPending } = useRegister();

  return (
    <div className={styles.authContainer}>
      <picture>
        <source media="(max-width: 30rem)" srcSet={bgMobile} />
        <img className={styles.decor} src={bgDesktop} alt="" aria-hidden="true" />
      </picture>

      <div className={styles.authCard}>
        <div className={styles.titleRow}>
          <button
            type="button"
            className={styles.back}
            onClick={() => navigate("/")}
            aria-label="Назад"
          >
            <img src="/BackButton.svg" alt="Выход из формы регистрации"/>
          </button>
          <h1 className={styles.title}>Регистрация</h1>
        </div>

        <form
          className={styles.form}
          onSubmit={handleSubmit(({ confirmPassword, ...payload }) => {
            mutate(payload);
          })}
          noValidate
        >
          <div className={styles.fields}>
            <div className={styles.areaField}>
              <div className={styles.field}>
                <label htmlFor="reg-name" className={styles.srOnly}>Имя</label>
                <UserIcon className={styles.icon} />
                <input
                  id="reg-name"
                  className={styles.input}
                  placeholder="Никнейм"
                  maxLength={250}
                  autoComplete="name"
                  {...register("username")}
                />
              </div>
              {errors.username && (
                <p className={styles.errorText}>
                  {errors.username.message}
                </p>
              )}
            </div>

            <div className={styles.areaField}>
              <div className={styles.field}>
                <label htmlFor="reg-email" className={styles.srOnly}>Почта</label>
                <MailIcon className={styles.icon} />
                <input
                  id="reg-email"
                  className={styles.input}
                  type="email"
                  placeholder="Почта"
                  maxLength={150}
                  autoComplete="email"
                  {...register("email")}
                />
              </div>
              {errors.email && (
                <p className={styles.errorText}>
                  {errors.email.message}
                </p>
              )}
            </div>

            <div className={styles.areaField}>
              <div className={styles.field}>
                <label htmlFor="reg-password" className={styles.srOnly}>Пароль</label>
                <LockIcon className={styles.icon} />
                <input
                  id="reg-password"
                  className={styles.input}
                  type={showPassword ? "text" : "password"}
                  placeholder="Пароль"
                  maxLength={100}
                  autoComplete="new-password"
                  {...register("password")}
                />
                <button
                  type="button"
                  className={styles.eyeBtn}
                  onClick={() => setShowPassword((v) => !v)}
                  aria-label={showPassword ? "Скрыть пароль" : "Показать пароль"}
                >
                  <EyeIcon className={styles.icon} />
                </button>
              </div>
              {errors.password && (
                <p className={styles.errorText}>
                  {errors.password.message}
                </p>
              )}
            </div>

            <div className={styles.areaField}>
              <div className={styles.fieldWrap}>
                <div
                  className={`${styles.field} ${errors.confirmPassword ? styles.fieldError : ""}`}
                >
                  <label htmlFor="reg-password-confirm" className={styles.srOnly}>
                    Повторите пароль
                  </label>
                  <LockIcon className={styles.icon} />
                  <input
                    id="reg-password-confirm"
                    className={styles.input}
                    type={showConfirm ? "text" : "password"}
                    placeholder="Повторите пароль"
                    maxLength={100}
                    autoComplete="new-password"
                    aria-invalid={!!errors.confirmPassword}
                    aria-describedby={errors.confirmPassword ? "reg-confirm-error" : undefined}
                    {...register("confirmPassword")}
                  />
                  <button
                    type="button"
                    className={styles.eyeBtn}
                    onClick={() => setShowConfirm((v) => !v)}
                    aria-label={showConfirm ? "Скрыть пароль" : "Показать пароль"}
                  >
                    <EyeIcon className={styles.icon} />
                  </button>
                </div>
                {errors.confirmPassword && (
                  <p id="reg-confirm-error" className={styles.errorText} role="alert">
                    {errors.confirmPassword.message}
                  </p>
                )}
              </div>
            </div>

            <p className={styles.terms}>
              Нажимая "Зарегистрироваться", вы принимаете{" "}
              <a href="/terms" target="_blank" rel="noreferrer">
                Пользовательское соглашение
              </a>
            </p>
            {errors.isPrivacyPolicyAccepted && (
              <p className={styles.errorText}>
                {errors.isPrivacyPolicyAccepted.message}
              </p>
            )}
            <label className={styles.privacyPolicy} htmlFor="privacyPolicy">
              <input
                type="checkbox"
                id="privacyPolicy"
                className={styles.checkboxInput}
                {...register("isPrivacyPolicyAccepted")}
              />
              <span className={styles.checkboxBox} aria-hidden="true" />
              <span>
                Даю согласие на обработку персональных данных в соответствии с{" "}
                <a href="/privacy-policy" target="_blank" rel="noreferrer">
                  Согласием на обработку персональных данных
                </a>
              </span>
            </label>
          </div>

          <div className={styles.actions}>
            <button
              id="reg-btn"
              type="submit"
              className={styles.submitBtn}
              disabled={!isValid || isPending}
            >
              Зарегистрироваться
            </button>

            <p className={styles.loginText}>
              Уже есть аккаунт?{" "}
              <a href="/login" className={styles.loginLink} data-link>Войти</a>
            </p>
          </div>
        </form>
      </div>
    </div>
  );
};

export default RegisterForm;