import {
  Component,
  HostListener,
  inject,
  computed,
  signal
} from '@angular/core';

import {
  Router,
  RouterLink,
  RouterLinkActive
} from '@angular/router';

import {
  LucideAngularModule,
  Search,
  UserRound,
  Heart,
  ShoppingBag,
  Menu,
  X,
  ArrowUpRight,
  LogOut,
  Package,
  LayoutDashboard,
  LogIn,
  UserPlus
} from 'lucide-angular';

import { AuthService } from '../../../core/services/auth.service';
import { CartStateService } from '../../../core/services/cart-state.service';
import { WishlistStateService } from '../../../core/services/wishlist-state.service';

@Component({
  selector: 'app-header',
  imports: [
    RouterLink,
    RouterLinkActive,
    LucideAngularModule
  ],
  templateUrl: './header.html',
  styleUrl: './header.scss'
})
export class Header {

  // ========================================
  // Services
  // ========================================

  private readonly authService = inject(AuthService);
  private readonly router = inject(Router);
  private readonly cartState = inject(CartStateService);
  private readonly wishlistState = inject(WishlistStateService);

  // ========================================
  // Icons
  // ========================================

  readonly SearchIcon = Search;
  readonly UserIcon = UserRound;
  readonly HeartIcon = Heart;
  readonly CartIcon = ShoppingBag;

  readonly MenuIcon = Menu;
  readonly CloseIcon = X;
  readonly ArrowIcon = ArrowUpRight;

  readonly LogoutIcon = LogOut;
  readonly OrdersIcon = Package;
  readonly DashboardIcon = LayoutDashboard;

  readonly LoginIcon = LogIn;
  readonly RegisterIcon = UserPlus;

  // ========================================
  // Shopping State
  // ========================================

  readonly cartCount = this.cartState.totalQuantity;

  readonly wishlistCount = this.wishlistState.totalItems;

  // ========================================
  // Menu State
  // ========================================

  readonly mobileMenuOpen = signal(false);

  readonly accountMenuOpen = signal(false);

  // ========================================
  // Authentication State
  // ========================================

  readonly isAuthenticated =
    this.authService.isAuthenticated;

  readonly currentUser =
    this.authService.currentUser;

  readonly canAccessAdmin =
    this.authService.canAccessAdmin;

  readonly isCustomer =
    this.authService.isCustomer;

  // ========================================
  // User Information
  // ========================================

  readonly userFullName = computed(() => {

    const user = this.currentUser();

    if (!user) {
      return '';
    }

    return `${user.firstName} ${user.lastName}`.trim();

  });

  readonly userInitials = computed(() => {

    const user = this.currentUser();

    if (!user) {
      return '';
    }

    return (
      user.firstName.charAt(0) +
      user.lastName.charAt(0)
    ).toUpperCase();

  });

  // ========================================
  // Navigation
  // ========================================

  readonly navigation = [

    {
      label: 'Home',
      path: '/'
    },

    {
      label: 'Shop',
      path: '/catalog'
    },

    {
      label: 'Collections',
      path: '/collections'
    },

    {
      label: 'About us',
      path: '/about'
    },

    {
      label: 'Contact',
      path: '/contact'
    }

  ];

  // ========================================
  // Account Menu
  // ========================================

  toggleAccountMenu(): void {

    this.closeMobileMenu();

    if (!this.isAuthenticated()) {

      this.router.navigate(['/login']);

      return;

    }

    this.accountMenuOpen.update(
      value => !value
    );

  }

  closeAccountMenu(): void {

    this.accountMenuOpen.set(false);

  }

  // ========================================
  // Mobile Menu
  // ========================================

  toggleMobileMenu(): void {

    this.closeAccountMenu();

    this.mobileMenuOpen.update(
      value => !value
    );

  }

  closeMobileMenu(): void {

    this.mobileMenuOpen.set(false);

  }

  closeAllMenus(): void {

    this.closeMobileMenu();

    this.closeAccountMenu();

  }

  // ========================================
  // Logout
  // ========================================

  logout(): void {

    this.authService.logout();

    this.closeAllMenus();

    this.router.navigate(['/login']);

  }

  // ========================================
  // Document Click
  // ========================================

  @HostListener('document:click', ['$event'])
  onDocumentClick(event: MouseEvent): void {

    const target = event.target;

    if (
      target instanceof Element &&
      !target.closest('.account-wrapper')
    ) {

      this.closeAccountMenu();

    }

  }

  // ========================================
  // Keyboard Events
  // ========================================

  @HostListener('document:keydown.escape')
  onEscape(): void {

    this.closeAllMenus();

  }

  // ========================================
  // Window Resize
  // ========================================

  @HostListener('window:resize')
  onResize(): void {

    if (window.innerWidth > 900) {

      this.closeMobileMenu();

    }

    if (window.innerWidth <= 480) {

      this.closeAccountMenu();

    }

  }

}