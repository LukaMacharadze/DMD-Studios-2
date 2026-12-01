import {
  Component,
  DestroyRef,
  inject,
  signal
} from '@angular/core';

import {
  AbstractControl,
  FormBuilder,
  ReactiveFormsModule,
  ValidationErrors,
  Validators
} from '@angular/forms';

import {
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

// ========================================
// Custom Validators
// ========================================

function passwordMatchValidator(
  control: AbstractControl
): ValidationErrors | null {

  const password = control.get('password')?.value;
  const confirmPassword = control.get('confirmPassword')?.value;

  return password === confirmPassword
    ? null
    : { passwordMismatch: true };

}

function nonWhitespaceValidator(
  control: AbstractControl
): ValidationErrors | null {

  const value = String(control.value ?? '');

  return value.trim().length > 0
    ? null
    : { whitespace: true };

}

@Component({
  selector: 'app-register',
  imports: [
    ReactiveFormsModule,
    RouterLink,
    LucideAngularModule
  ],
  templateUrl: './register.html',
  styleUrl: './register.scss'
})
export class Register {

  // ========================================
  // Services
  // ========================================

  private readonly formBuilder = inject(FormBuilder);
  private readonly authService = inject(AuthService);
  private readonly router = inject(Router);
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
  readonly showConfirmPassword = signal(false);

  readonly errorMessage = signal<string | null>(null);

  // ========================================
  // Registration Form
  // ========================================

  readonly registerForm = this.formBuilder.nonNullable.group({

    firstName: [
      '',
      [
        Validators.required,
        Validators.maxLength(50),
        nonWhitespaceValidator
      ]
    ],

    lastName: [
      '',
      [
        Validators.required,
        Validators.maxLength(50),
        nonWhitespaceValidator
      ]
    ],

    email: [
      '',
      [
        Validators.required,
        Validators.email,
        Validators.maxLength(256)
      ]
    ],

    password: [
      '',
      [
        Validators.required,
        Validators.minLength(8),
        Validators.maxLength(128),
        Validators.pattern(
          /^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[^A-Za-z0-9\s]).+$/
        )
      ]
    ],

    confirmPassword: [
      '',
      [
        Validators.required,
        Validators.maxLength(128)
      ]
    ]

  }, {
    validators: passwordMatchValidator
  });

  // ========================================
  // Form Controls
  // ========================================

  get firstName() {
    return this.registerForm.controls.firstName;
  }

  get lastName() {
    return this.registerForm.controls.lastName;
  }

  get email() {
    return this.registerForm.controls.email;
  }

  get password() {
    return this.registerForm.controls.password;
  }

  get confirmPassword() {
    return this.registerForm.controls.confirmPassword;
  }

  // ========================================
  // Password Visibility
  // ========================================

  togglePassword(): void {
    this.showPassword.update(value => !value);
  }

  toggleConfirmPassword(): void {
    this.showConfirmPassword.update(value => !value);
  }

  // ========================================
  // Form Submission
  // ========================================

  onSubmit(): void {

    if (this.isLoading()) {
      return;
    }

    this.errorMessage.set(null);

    if (this.registerForm.invalid) {

      this.registerForm.markAllAsTouched();

      return;

    }

    this.isLoading.set(true);

    const formValue = this.registerForm.getRawValue();

    this.authService.register({

      firstName: formValue.firstName.trim(),
      lastName: formValue.lastName.trim(),
      email: formValue.email.trim(),
      password: formValue.password,
      confirmPassword: formValue.confirmPassword

    })
      .pipe(
        takeUntilDestroyed(this.destroyRef),
        finalize(() => this.isLoading.set(false))
      )
      .subscribe({

        next: () => {
          this.router.navigate(['/']);
        },

        error: (error: HttpErrorResponse) => {
          this.handleRegistrationError(error);
        }

      });

  }

  // ========================================
  // Error Handling
  // ========================================

  private handleRegistrationError(
    error: HttpErrorResponse
  ): void {

    if (error.status === 0) {

      this.errorMessage.set(
        'Unable to connect to the server. Please try again.'
      );

      return;

    }

    if (error.status === 409) {

      this.errorMessage.set(
        'An account with this email address already exists.'
      );

      return;

    }

    if (error.status === 400) {

      const validationErrors = error.error?.errors;

      if (
        validationErrors &&
        typeof validationErrors === 'object'
      ) {

        const messages = Object.values(validationErrors)
          .flat()
          .filter(
            (message): message is string =>
              typeof message === 'string'
          );

        if (messages.length > 0) {

          this.errorMessage.set(messages.join(' '));

          return;

        }

      }

      this.errorMessage.set(
        'Please check your information and try again.'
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
      'Unable to create your account. Please try again.'
    );

  }

}