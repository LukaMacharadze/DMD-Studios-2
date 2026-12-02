import { Routes } from '@angular/router';

import { guestGuard } from './core/guards/guest.guard';
import { customerGuard } from './core/guards/customer.guard';
import { adminGuard } from './core/guards/admin.guard';
import { adminOnlyGuard } from './core/guards/admin-only.guard';

export const routes: Routes = [

  // ========================================
  // Administration
  // ========================================

  {
    path: 'admin',
    canActivate: [adminGuard],
    canActivateChild: [adminGuard],

    loadComponent: () =>
      import('./layouts/admin/admin-layout/admin-layout')
        .then(m => m.AdminLayout),

    children: [

      {
        path: '',
        pathMatch: 'full',
        redirectTo: 'dashboard'
      },

      {
        path: 'dashboard',
        title: 'Dashboard | DMD Studios Admin',
        loadComponent: () =>
          import('./features/admin/dashboard/dashboard')
            .then(m => m.Dashboard)
      },

      {
  path: 'products',
  title: 'Products | DMD Studios Admin',
  loadComponent: () =>
    import('./features/admin/products/products')
      .then(m => m.Products)
},

{
  path: 'categories',
  title: 'Categories | DMD Studios Admin',
  data: { entity: 'categories' },
  loadComponent: () =>
    import('./features/admin/catalog-management/catalog-management')
      .then(m => m.CatalogManagement)
},
{
  path: 'brands',
  title: 'Brands | DMD Studios Admin',
  data: { entity: 'brands' },
  loadComponent: () =>
    import('./features/admin/catalog-management/catalog-management')
      .then(m => m.CatalogManagement)
},
{
  path: 'colors',
  title: 'Colors | DMD Studios Admin',
  data: { entity: 'colors' },
  loadComponent: () =>
    import('./features/admin/catalog-management/catalog-management')
      .then(m => m.CatalogManagement)
},
{
  path: 'materials',
  title: 'Materials | DMD Studios Admin',
  data: { entity: 'materials' },
  loadComponent: () =>
    import('./features/admin/catalog-management/catalog-management')
      .then(m => m.CatalogManagement)
},

{
  path: 'orders',
  title: 'Orders | DMD Studios Admin',
  canActivate: [adminOnlyGuard],
  loadComponent: () =>
    import('./features/admin/orders/orders')
      .then(m => m.Orders)
},

{
  path: 'inventory',
  title: 'Inventory | DMD Studios Admin',
  loadComponent: () =>
    import('./features/admin/inventory/inventory')
      .then(m => m.Inventory)
},

{
  path: 'delivery-methods',
  title: 'Delivery Methods | DMD Studios Admin',
  loadComponent: () =>
    import('./features/admin/delivery-methods/delivery-methods')
      .then(m => m.DeliveryMethods)
},

{
  path: 'users',
  title: 'Users Management | DMD Studios Admin',
  canActivate: [adminOnlyGuard],
  loadComponent: () =>
    import('./features/admin/users/users')
      .then(m => m.Users)
},

{
  path: 'promotions',
  title: 'Promotions | DMD Studios Admin',
  loadComponent: () =>
    import('./features/admin/promotions/promotions')
      .then(m => m.Promotions)
},

{
  path: 'reviews',
  title: 'Reviews | DMD Studios Admin',
  loadComponent: () =>
    import('./features/admin/reviews/reviews')
      .then(m => m.Reviews)
},



    ]
  },

  // ========================================
  // Storefront
  // ========================================

  {
    path: '',

    loadComponent: () =>
      import('./layouts/storefront/storefront-layout/storefront-layout')
        .then(m => m.StorefrontLayout),

    children: [

      {
        path: '',
        pathMatch: 'full',
        loadComponent: () =>
          import('./features/home/home/home')
            .then(m => m.Home)
      },

      {
        path: 'catalog',
        title: 'Shop | DMD Studios',
        loadComponent: () =>
          import('./features/catalog/catalog/catalog')
            .then(m => m.Catalog)
      },

      {
  path: 'about',
  title: 'About us | DMD Studios',
  loadComponent: () =>
    import('./features/about/about/about')
      .then(m => m.About)
},
{
  path: 'contact',
  title: 'Contact | DMD Studios',
  loadComponent: () =>
    import('./features/contact/contact/contact')
      .then(m => m.Contact)
},

      {
        path: 'products/:slug',
        title: 'Product Details | DMD Studios',
        loadComponent: () =>
          import('./features/product-details/product-details/product-details')
            .then(m => m.ProductDetails)
      },

      // ========================================
      // Authentication
      // ========================================

      {
        path: 'login',
        canActivate: [guestGuard],
        loadComponent: () =>
          import('./features/auth/login/login')
            .then(m => m.Login),
        title: 'Sign In | DMD Studios'
      },

      {
        path: 'register',
        canActivate: [guestGuard],
        loadComponent: () =>
          import('./features/auth/register/register')
            .then(m => m.Register),
        title: 'Create Account | DMD Studios'
      },

      // ========================================
      // Shopping
      // ========================================

      {
        path: 'cart',
        canActivate: [customerGuard],
        loadComponent: () =>
          import('./features/cart/cart/cart')
            .then(m => m.Cart),
        title: 'Shopping Cart | DMD Studios'
      },

      {
        path: 'checkout',
        canActivate: [customerGuard],
        loadComponent: () =>
          import('./features/checkout/checkout/checkout')
            .then(m => m.Checkout),
        title: 'Checkout | DMD Studios'
      },

      {
        path: 'order-confirmation/:orderId',
        canActivate: [customerGuard],
        loadComponent: () =>
          import('./features/checkout/order-confirmation/order-confirmation')
            .then(m => m.OrderConfirmation),
        title: 'Order Confirmation | DMD Studios'
      },

      // ========================================
      // Customer Orders
      // ========================================

      {
        path: 'account/orders',
        canActivate: [customerGuard],
        loadComponent: () =>
          import('./features/orders/my-orders/my-orders')
            .then(m => m.MyOrders),
        title: 'My Orders | DMD Studios'
      },

      {
        path: 'account/orders/:orderId',
        canActivate: [customerGuard],
        loadComponent: () =>
          import('./features/orders/order-details/order-details')
            .then(m => m.OrderDetails),
        title: 'Order Details | DMD Studios'
      },

      // ========================================
      // Wishlist
      // ========================================

      {
        path: 'wishlist',
        canActivate: [customerGuard],
        loadComponent: () =>
          import('./features/wishlist/wishlist/wishlist')
            .then(m => m.WishlistPage),
        title: 'My Wishlist | DMD Studios'
      },

      // ========================================
      // Customer Account
      // ========================================

      {
        path: 'account',
        canActivate: [customerGuard],
        title: 'My Account | DMD Studios',
        loadComponent: () =>
          import('./features/account/account/account')
            .then(m => m.Account)
      }

    ]
  },

  // ========================================
  // Fallback
  // ========================================

  {
    path: '**',
    redirectTo: ''
  }

];