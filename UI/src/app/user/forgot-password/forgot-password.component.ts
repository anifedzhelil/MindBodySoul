import { NgForm } from '@angular/forms';
import { Component, ViewChild } from '@angular/core';
import { AuthService } from 'src/app/services/auth/auth.service';
import { HttpErrorResponse } from '@angular/common/http';
import {faEnvelopeCircleCheck} from '@fortawesome/free-solid-svg-icons';

@Component({
  selector: 'app-forgot-password',
  templateUrl: './forgot-password.component.html',
  styleUrl: './forgot-password.component.css',
  standalone: false
})
export class ForgotPasswordComponent {
  @ViewChild('forgotForm') forgotForm: NgForm | undefined;
  showSuccess: boolean = false;
  errorMessage: string | null = null;
  faEnvelopeCircleCheck  =  faEnvelopeCircleCheck;

  constructor(private authService: AuthService) { }

  submitHandler(): void {
    if (!this.forgotForm) return;

    if (this.forgotForm.invalid) {
      this.forgotForm.control.markAllAsTouched();
      return;
    }

    this.authService.forgotPassword(this.forgotForm.value.email).subscribe({
      next: () => {
        this.showSuccess = true;
      },
          error: (error: HttpErrorResponse) => {
      // ValidationProblem returns messages grouped by field in error.errors
      const errors = error.error?.errors;
      this.errorMessage = errors
        ? Object.values(errors).flat().join(' ')
        : 'Неуспешно изпращане на имейл. Опитайте отново по-късно.';
    },

    });
  }
}
