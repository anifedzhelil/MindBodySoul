import { Component, OnDestroy, ViewChild } from '@angular/core';
import { NgForm } from '@angular/forms';
import { AuthService } from 'src/app/services/auth/auth.service';
import { Router } from '@angular/router';
import { Subscription } from 'rxjs';
import { faEye, faEyeSlash } from '@fortawesome/free-solid-svg-icons';
import { HttpErrorResponse } from '@angular/common/http';
@Component({
  selector: 'app-login',
  templateUrl: './login.component.html',
  styleUrls: ['./login.component.css'],
  standalone: false
})
export class LoginComponent implements OnDestroy {
  @ViewChild('loginForm') loginForm: NgForm | undefined;
  faEye = faEye;
  faEyeSlash = faEyeSlash;
  passwordIsVisible = false;
  private subscription: Subscription | undefined;
  errorMessage: string | null = null;

  constructor(
    private authService: AuthService,
    private router: Router
  ) { }


  submitHandler(): void {
    if (!this.loginForm) return;

    this.errorMessage = null;

    if (this.loginForm.invalid) {
      this.loginForm.control.markAllAsTouched();
      return;
    }


    const value: { email: string; password: string } = this.loginForm.value;

    this.subscription = this.authService.login(value).subscribe({
      next: () => {
        // Навигация към началната страница след успешен вход
        this.router.navigateByUrl('/');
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

  ngOnDestroy(): void {
    if (this.subscription) {
      this.subscription.unsubscribe();
    }
  }

  togglePasswordVisibility(): void {
    this.passwordIsVisible = !this.passwordIsVisible;
  }

}