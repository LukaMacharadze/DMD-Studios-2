import {
  Component,
  DestroyRef,
  inject,
  signal
} from '@angular/core';

import {
  FormBuilder,
  ReactiveFormsModule,
  Validators
} from '@angular/forms';

import {
  ActivatedRoute,
  Router,
  RouterLink
} from '@angular/router';

import { HttpErrorResponse } from '@angular/common/http';

import {
  LucideAngularModule,
  Eye,
  EyeOff,
  ArrowRight,
  ArrowLeft,
  LoaderCircle,
  AlertCircle
} from 'lucide-angular';

import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { finalize } from 'rxjs';

import { AuthService } from '../../../core/services/auth.service';

@Component({
  selector: 'app-login',
  imports: [
    ReactiveFormsModule,
    RouterLink,
    LucideAngularModule
  ],
  templateUrl: './login.html',
  styleUrl: './login.scss'
})
export class Login {

  // ========================================
  // Services
  // ========================================

  private readonly formBuilder = inject(FormBuilder);
  private readonly authService = inject(AuthService);
  private readonly router = inject(Router);
  private readonly route = inject(ActivatedRoute);
  private readonly destroyRef = inject(DestroyRef);

  // ========================================
  // Icons
  // ========================================

  readonly EyeIcon = Eye;
  readonly EyeOffIcon = EyeOff;
  readonly ArrowRightIcon = ArrowRight;
  readonly ArrowLeftIcon = ArrowLeft;
  readonly LoaderIcon = LoaderCircle;
  readonly AlertCircleIcon = AlertCircle;

  // ========================================
  // State
  // ========================================

  readonly isLoading = signal(false);
  readonly showPassword = signal(false);
  readonly errorMessage = signal<string | null>(null);

  // ========================================
  // Login Form
  // ========================================

  readonly loginForm = this.formBuilder.nonNullable.group({

    email: [
      '',
      [
        Validators.required,
        Validators.email
      ]
    ],

    password: [
      '',
      [
        Validators.required,
        Validators.maxLength(128)
      ]
    ]

  });

  // ========================================
  // Form Controls
  // ========================================

  get email() {
    return this.loginForm.controls.email;
  }

  get password() {
    return this.loginForm.controls.password;
  }

  // ========================================
  // Password Visibility
  // ========================================

  togglePassword(): void {
    this.showPassword.update(value => !value);
  }

  // ========================================
  // Form Submission
  // ========================================

  onSubmit(): void {

    if (this.isLoading()) {
      return;
    }

    this.errorMessage.set(null);

    if (this.loginForm.invalid) {

      this.loginForm.markAllAsTouched();

      return;

    }

    this.isLoading.set(true);

    const formValue = this.loginForm.getRawValue();

    this.authService.login({

      email: formValue.email.trim(),
      password: formValue.password

    })
      .pipe(
        takeUntilDestroyed(this.destroyRef),
        finalize(() => this.isLoading.set(false))
      )
      .subscribe({

        next: () => {
          this.redirectAfterLogin();
        },

        error: (error: HttpErrorResponse) => {
          this.handleLoginError(error);
        }

      });

  }

  // ========================================
  // Navigation
  // ========================================

  private redirectAfterLogin(): void {

    const returnUrl =
      this.route.snapshot.queryParamMap.get('returnUrl');

    if (
      returnUrl &&
      returnUrl.startsWith('/') &&
      !returnUrl.startsWith('//') &&
      !returnUrl.includes('\\') &&
      !/^\/(login|register)(\/|[?#;]|$)/i.test(returnUrl)
    ) {

      this.router.navigateByUrl(returnUrl);

      return;

    }

    this.router.navigate(['/']);

  }

  // ========================================
  // Error Handling
  // ========================================

  private handleLoginError(error: HttpErrorResponse): void {

    if (error.status === 0) {

      this.errorMessage.set(
        'Unable to connect to the server. Please try again.'
      );

      return;

    }

    if (error.status === 401 || error.status === 403) {

      this.errorMessage.set(
        'Invalid email or password, or account unavailable.'
      );

      return;

    }

    if (error.status === 429) {

      this.errorMessage.set(
        'Too many attempts. Please try again later.'
      );

      return;

    }

    this.errorMessage.set(
      'Unable to sign in. Please try again.'
    );

  }

}