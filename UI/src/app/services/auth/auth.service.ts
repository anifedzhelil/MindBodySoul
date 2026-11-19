import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { CookieService } from 'ngx-cookie-service';
import { BehaviorSubject, Observable, tap } from 'rxjs';
import { LoginRequest } from 'src/app/models/user/login-request.model';
import { RegisterRequest } from 'src/app/models/user/register-request.model';
import { ResetPasswordRequest } from 'src/app/models/user/reset-password-request';
import { User } from 'src/app/models/user/user.module';
import { environment } from 'src/environments/environment';

@Injectable({
  providedIn: 'root',
})
export class AuthService {
  private user$$ = new BehaviorSubject<User | undefined>(
    this.getUserFromLocalStorage(),
  );
  user$ = this.user$$.asObservable();

  constructor(
    private http: HttpClient,
    private cookieService: CookieService,
  ) {}

  login(request: LoginRequest): Observable<User> {
    return this.http
      .post<User>(`${environment.apiBaseUrl}/api/auth/login`, request)
      .pipe(
        tap((response) => {
          const user: User = {
            userName: response.userName,
            roles: response.roles,
            userId: response.userId,
            token: response.token,
          };
          this.setUser(user);

          this.cookieService.set(
            'Authorization',
            `Bearer ${response.token}`,
            undefined,
            '/',
            undefined,
            true,
            'Strict',
          );
        }),
      );
  }

  setUser(user: User): void {
    localStorage.setItem('user', JSON.stringify(user));
    this.user$$.next(user);
  }

  getUser(): User | undefined {
    return this.user$$.value;
  }

  register(request: RegisterRequest): Observable<void> {
    return this.http.post<any>(
      `${environment.apiBaseUrl}/api/auth/register`,
      request,
    );
  }

  logout(): void {
    localStorage.removeItem('user');
    this.cookieService.delete('Authorization', '/');
    this.user$$.next(undefined);
  }

  forgotPassword(email: string): Observable<void> {
    return this.http.post<void>(
      `${environment.apiBaseUrl}/api/auth/forgot-password`,
      { email },
    );
  }

  resetPassword(request: ResetPasswordRequest): Observable<void> {
    return this.http.post<void>(
      `${environment.apiBaseUrl}/api/auth/reset-password`,
      request,
    );
  }

  private getUserFromLocalStorage(): User | undefined {
    const user = localStorage.getItem('user');
    return user ? JSON.parse(user) : undefined;
  }
}
