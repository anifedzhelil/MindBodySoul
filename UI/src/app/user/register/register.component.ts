import { Component } from '@angular/core';
import { FormBuilder, Validators } from '@angular/forms';
import { Router } from '@angular/router';
import { RegisterRequest } from 'src/app/models/user/register-request.model';
import { AuthService } from 'src/app/services/auth/auth.service';
import { matchPasswordsValidator } from 'src/app/shared/validators/password/match-paswords-validator';
import { appPasswordValidator } from 'src/app/shared/validators/password/password-validator';
import { faEye, faEyeSlash } from '@fortawesome/free-solid-svg-icons';
import { HttpErrorResponse } from '@angular/common/http';

@Component({
  selector: 'app-register',
  templateUrl: './register.component.html',
  styleUrls: ['./register.component.css'],
  standalone: false
})
export class RegisterComponent {
  form = this.fb.group({
    userName: ['', [Validators.required]],
    email: ['', [Validators.required, Validators.email]],
    passGroup: this.fb.group(
      {
        password: ['', [Validators.required, appPasswordValidator()]],
        repeatPassword: ['', [Validators.required]],
      },
      { validators: [matchPasswordsValidator('password', 'repeatPassword')] }
    ),
  });

  errorMessage: string | null = null;
  faEye = faEye;
  faEyeSlash = faEyeSlash;
  repeatPasswordIsVisible = false;
  passwordIsVisible = false;

  get userName() {
    return this.form.get('userName');
  }

  get userNameErrors() {
    return this.userName?.errors;
  }

  get email() {
    return this.form.get('email');
  }

  get emailErrors() {
    return this.email?.errors;
  }

  get passGroup() {
    return this.form.get('passGroup');
  }

  get password() {
    return this.passGroup?.get('password');
  }

  get repeatPassword() {
    return this.passGroup?.get('repeatPassword');
  }


  get passwordErrors() {
    return this.password?.errors;
  }

  get repeatPasswordErrors() {
    return this.repeatPassword?.errors;
  }

  constructor(
    private fb: FormBuilder,
    private authService: AuthService,
    private router: Router
  ) { }

  register(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    if (!this.userName?.value?.trim()) {
      this.errorMessage = 'Потребителското име не може да е празно.';
      return;
    }

    const registerRequest: RegisterRequest = {
      email: this.email?.value || '',
      password: this.password?.value || '',
      userName: this.userName?.value || '',
    };

    this.authService.register(registerRequest).subscribe({
      next: (data) => {
        this.router.navigateByUrl('/login');
      },
      error: (error: HttpErrorResponse) => {
      // ValidationProblem returns messages grouped by field in error.errors
      const errors = error.error?.errors;
      this.errorMessage = errors
        ? Object.values(errors).flat().join(' ')
        : 'Възникна грешка. Опитайте отново.';
    },
    });
  }

  toggleRepeatPasswordVisibility(): void {
    this.repeatPasswordIsVisible = !this.repeatPasswordIsVisible;
  }

  togglePasswordVisibility(): void {
    this.passwordIsVisible = !this.passwordIsVisible;
  }
}

