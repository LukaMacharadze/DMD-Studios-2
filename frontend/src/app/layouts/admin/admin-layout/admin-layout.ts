import {
  Component,
  inject,
  computed,
  signal
} from '@angular/core';

import {
  Router,
  RouterLink,
  RouterLinkActive,
  RouterOutlet
} from '@angular/router';

import {
  LucideAngularModule,
  LayoutDashboard,
  Package,
  ShoppingCart,
  Warehouse,
  Users,
  Layers,
  Tag,
  Palette,
  Boxes,
  Percent,
  Star,
  Truck,
  LogOut,
  ArrowUpRight,
  Menu,
  X
} from 'lucide-angular';

import { AuthService } from '../../../core/services/auth.service';

@Component({
  selector: 'app-admin-layout',
  standalone: true,
  imports: [
    RouterOutlet,
    RouterLink,
    RouterLinkActive,
    LucideAngularModule
  ],
  templateUrl: './admin-layout.html',
  styleUrl: './admin-layout.scss'
})
export class AdminLayout {

  // ========================================
  // Services
  // ========================================

  private readonly authService = inject(AuthService);
  private readonly router = inject(Router);

  // ========================================
  // State
  // ========================================

  readonly sidebarOpen = signal(false);

  readonly currentUser = this.authService.currentUser;
  readonly isAdmin = this.authService.isAdmin;

  readonly userFullName = computed(() => {

    const user = this.currentUser();

    return user
      ? `${user.firstName} ${user.lastName}`
      : '';

  });

  readonly userInitials = computed(() => {

    const user = this.currentUser();

    return user
      ? (
          user.firstName.charAt(0) +
          user.lastName.charAt(0)
        ).toUpperCase()
      : '';

  });

  // ========================================
  // Icons
  // ========================================

  readonly MenuIcon = Menu;
  readonly CloseIcon = X;
  readonly LogoutIcon = LogOut;
  readonly ExternalIcon = ArrowUpRight;

  // ========================================
  // Navigation
  // ========================================

  readonly navigation = [

    {
      title: 'OVERVIEW',
      items: [
        {
          label: 'Dashboard',
          path: '/admin/dashboard',
          icon: LayoutDashboard,
          enabled: true,
          adminOnly: false
        }
      ]
    },

    {
  title: 'CATALOG',
  items: [
    {
      label: 'Products',
      path: '/admin/products',
      icon: Package,
      enabled: true,
      adminOnly: false
    },
    {
      label: 'Categories',
      path: '/admin/categories',
      icon: Layers,
      enabled: true,
      adminOnly: false
    },
    {
      label: 'Brands',
      path: '/admin/brands',
      icon: Tag,
      enabled: true,
      adminOnly: false
    },
    {
      label: 'Colors',
      path: '/admin/colors',
      icon: Palette,
      enabled: true,
      adminOnly: false
    },
    {
      label: 'Materials',
      path: '/admin/materials',
      icon: Boxes,
      enabled: true,
      adminOnly: false
    }
  ]
},

    {
      title: 'OPERATIONS',
      items: [
        {
  label: 'Orders',
  path: '/admin/orders',
  icon: ShoppingCart,
  enabled: true,
  adminOnly: true
},
       {
  label: 'Inventory',
  path: '/admin/inventory',
  icon: Warehouse,
  enabled: true,
  adminOnly: false
},
        {
          label: 'Delivery methods',
          path: '/admin/delivery-methods',
          icon: Truck,
          enabled: true,
          adminOnly: false
        }
      ]
    },

    {
      title: 'MANAGEMENT',
      items: [
        {
          label: 'Users',
          path: '/admin/users',
          icon: Users,
          enabled: true,
          adminOnly: true
        },
        {
          label: 'Promotions',
          path: '/admin/promotions',
          icon: Percent,
          enabled: true,
          adminOnly: false
        },
        {
          label: 'Reviews',
          path: '/admin/reviews',
          icon: Star,
          enabled: true,
          adminOnly: false
        }
      ]
    }

  ];

  // ========================================
  // Sidebar
  // ========================================

  toggleSidebar(): void {

    this.sidebarOpen.update(value => !value);

  }

  closeSidebar(): void {

    this.sidebarOpen.set(false);

  }

  // ========================================
  // Logout
  // ========================================

  logout(): void {

    this.authService.logout();

    this.router.navigate(['/login']);

  }

}