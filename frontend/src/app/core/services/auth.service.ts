import {
  Injectable,
  inject,
  signal,
  computed
} from '@angular/core';

import { HttpClient } from '@angular/common/http';
import { Observable, tap } from 'rxjs';

import { environment } from '../../../environments/environment';

import {
  LoginRequest,
  RegisterRequest,
  AuthResponse,
  AuthUser,
  UserRole
} from '../models/auth.model';

@Injectable({
  providedIn: 'root'
})
export class AuthService {

  private readonly http = inject(HttpClient);
  private readonly apiUrl = `${environment.apiUrl}/auth`;

  // ========================================
  // Storage
  // ========================================

  private readonly storageKey = 'dmd_auth_session';

  private readonly session = signal<AuthResponse | null>(
    this.restoreSession()
  );

  private expirationTimer: ReturnType<typeof setTimeout> | null = null;

  // ========================================
  // Authentication State
  // ========================================

  readonly currentUser = this.session.asReadonly();

  readonly isAuthenticated = computed(
    () => this.session() !== null
  );

  readonly roles = computed(
    () => this.session()?.roles ?? []
  );

  readonly isAdmin = computed(
    () => this.roles().includes('Admin')
  );

  readonly isManager = computed(
    () => this.roles().includes('Manager')
  );

  readonly isCustomer = computed(
    () => this.roles().includes('Customer')
  );

  readonly canAccessAdmin = computed(
    () => this.isAdmin() || this.isManager()
  );

  constructor() {
    this.scheduleExpiration();
  }

  // ========================================
  // Login
  // ========================================

  login(request: LoginRequest): Observable<AuthResponse> {
    return this.http.post<AuthResponse>(
      `${this.apiUrl}/login`,
      request
    ).pipe(
      tap(response => this.saveSession(response))
    );
  }

  // ========================================
  // Registration
  // ========================================

  register(request: RegisterRequest): Observable<AuthResponse> {
    return this.http.post<AuthResponse>(
      `${this.apiUrl}/register`,
      request
    ).pipe(
      tap(response => this.saveSession(response))
    );
  }

  // ========================================
  // Current User
  // ========================================

  getCurrentUser(): Observable<AuthUser> {
    return this.http.get<AuthUser>(
      `${this.apiUrl}/me`
    );
  }


  updateSessionProfile(
  user: {
    id: string;
    firstName: string;
    lastName: string;
    email: string;
  }
): void {

  const session = this.session();

  if (!session || session.userId !== user.id) {
    return;
  }

  this.saveSession({
    ...session,
    firstName: user.firstName,
    lastName: user.lastName,
    email: user.email
  });

}

  // ========================================
  // Token
  // ========================================

  getToken(): string | null {

    const session = this.session();

    if (!session) {
      return null;
    }

    if (this.isTokenExpired(session.expiresAt)) {
      this.logout();
      return null;
    }

    return session.token;

  }

  // ========================================
  // Role Management
  // ========================================

  hasRole(role: UserRole): boolean {
    return this.roles().includes(role);
  }

  hasAnyRole(roles: UserRole[]): boolean {
    return roles.some(role => this.hasRole(role));
  }

  // ========================================
  // Logout
  // ========================================

  logout(): void {

    this.clearExpirationTimer();

    localStorage.removeItem(this.storageKey);

    this.session.set(null);

  }

  // ========================================
  // Session Management
  // ========================================

  private saveSession(response: AuthResponse): void {

    localStorage.setItem(
      this.storageKey,
      JSON.stringify(response)
    );

    this.session.set(response);

    this.scheduleExpiration();

  }

  private restoreSession(): AuthResponse | null {

    try {

      const storedSession = localStorage.getItem(
        this.storageKey
      );

      if (!storedSession) {
        return null;
      }

      const session = JSON.parse(
        storedSession
      ) as AuthResponse;

      if (
        !session.token ||
        !Array.isArray(session.roles) ||
        this.isTokenExpired(session.expiresAt)
      ) {
        localStorage.removeItem(this.storageKey);
        return null;
      }

      return session;

    } catch {

      localStorage.removeItem(this.storageKey);

      return null;

    }

  }

  // ========================================
  // Token Expiration
  // ========================================

  private isTokenExpired(expiresAt: string): boolean {

    const expiration = new Date(expiresAt).getTime();

    return !Number.isFinite(expiration)
      || expiration <= Date.now();

  }

  private scheduleExpiration(): void {

    this.clearExpirationTimer();

    const session = this.session();

    if (!session) {
      return;
    }

    const remainingTime =
      new Date(session.expiresAt).getTime() - Date.now();

    if (!Number.isFinite(remainingTime) || remainingTime <= 0) {
      this.logout();
      return;
    }

    this.expirationTimer = setTimeout(() => {
      this.logout();
    }, remainingTime);

  }

  private clearExpirationTimer(): void {

    if (this.expirationTimer !== null) {

      clearTimeout(this.expirationTimer);

      this.expirationTimer = null;

    }

  }

}