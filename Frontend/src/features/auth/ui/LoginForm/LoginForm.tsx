import styles from "./LoginForm.module.css"
import { useForm } from "react-hook-form";
import { type LoginRequest, loginSchema } from "@/features/auth";
import { zodResolver } from "@hookform/resolvers/zod";
import { useLogin } from "@/features/auth";
import bgDesktop from "@/shared/assets/RegistrationBG.svg";
import bgMobile from "@/shared/assets/RegistrationBGMobile.svg";
import { useState } from "react";
import { useNavigate } from "react-router";
import { EyeIcon, LockIcon, MailIcon } from "@/shared/assets/AuthIcons.tsx";

const LoginForm = () => {
  const navigate = useNavigate();
  const [showPassword, setShowPassword] = useState(false);

  const { mutate, isPending } = useLogin();

  const {
    register,
    handleSubmit,
    formState: { errors },
  } = useForm<LoginRequest>({
    resolver: zodResolver(loginSchema),
  });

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
            <img src="/BackButton.svg" alt="Выход из формы входа" />
          </button>
          <h1 className={styles.title}>Вход</h1>
        </div>

        <form
          className={styles.form}
          onSubmit={handleSubmit((data) => mutate(data))}
          noValidate
        >
          <div className={styles.fields}>
            <div className={styles.fieldWrap}>
              <div className={`${styles.field} ${errors.email ? styles.fieldError : ""}`}>
                <label htmlFor="login-email" className={styles.srOnly}>Почта</label>
                <MailIcon className={styles.icon} />
                <input
                  id="login-email"
                  className={styles.input}
                  type="email"
                  placeholder="Почта"
                  maxLength={150}
                  autoComplete="email"
                  aria-invalid={!!errors.email}
                  aria-describedby={errors.email ? "login-email-error" : undefined}
                  {...register("email")}
                />
              </div>
              {errors.email && (
                <p id="login-email-error" className={styles.errorText} role="alert">
                  {errors.email.message}
                </p>
              )}
            </div>

            <div className={styles.fieldWrap}>
              <div className={`${styles.field} ${errors.password ? styles.fieldError : ""}`}>
                <label htmlFor="login-password" className={styles.srOnly}>Пароль</label>
                <LockIcon className={styles.icon} />
                <input
                  id="login-password"
                  className={styles.input}
                  type={showPassword ? "text" : "password"}
                  placeholder="Пароль"
                  maxLength={100}
                  autoComplete="current-password"
                  aria-invalid={!!errors.password}
                  aria-describedby={errors.password ? "login-password-error" : undefined}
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
                <p id="login-password-error" className={styles.errorText} role="alert">
                  {errors.password.message}
                </p>
              )}
            </div>
          </div>

          <div className={styles.actions}>
            <button
              id="login-btn"
              type="submit"
              className={styles.submitBtn}
              disabled={isPending}
            >
              Войти
            </button>

            <p className={styles.loginText}>
              Нет аккаунта?{" "}
              <a href="/register" className={styles.loginLink} data-link>
                Зарегистрироваться
              </a>
            </p>
          </div>
        </form>
      </div>
    </div>
  );
};

export default LoginForm;