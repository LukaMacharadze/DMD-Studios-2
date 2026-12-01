import {
  Component,
  OnInit,
  inject,
  signal,
  computed
} from '@angular/core';

import { CommonModule } from '@angular/common';

import {
  Observable,
  forkJoin,
  of,
  switchMap,
  map,
  finalize
} from 'rxjs';

import {
  LucideAngularModule,
  Package,
  ShoppingCart,
  Wallet,
  TriangleAlert,
  RefreshCw,
  Warehouse
} from 'lucide-angular';

import { AuthService } from '../../../core/services/auth.service';
import { ProductService } from '../../../core/services/product.service';
import { OrderService } from '../../../core/services/order.service';
import { InventoryService } from '../../../core/services/inventory.service';

import { Order } from '../../../core/models/order.model';
import { Inventory } from '../../../core/models/inventory.model';

@Component({
  selector: 'app-dashboard',
  standalone: true,
  imports: [
    CommonModule,
    LucideAngularModule
  ],
  templateUrl: './dashboard.html',
  styleUrl: './dashboard.scss'
})
export class Dashboard implements OnInit {

  // ========================================
  // Services
  // ========================================

  private readonly authService = inject(AuthService);
  private readonly productService = inject(ProductService);
  private readonly orderService = inject(OrderService);
  private readonly inventoryService = inject(InventoryService);

  // ========================================
  // Icons
  // ========================================

  readonly ProductsIcon = Package;
  readonly OrdersIcon = ShoppingCart;
  readonly RevenueIcon = Wallet;
  readonly WarningIcon = TriangleAlert;
  readonly RefreshIcon = RefreshCw;
  readonly WarehouseIcon = Warehouse;

  // ========================================
  // State
  // ========================================

  readonly isAdmin = this.authService.isAdmin;

  readonly isLoading = signal(true);

  readonly errorMessage = signal<string | null>(null);

  readonly totalProducts = signal(0);

  readonly totalOrders = signal(0);

  readonly totalRevenue = signal(0);

  readonly lowStockCount = signal(0);

  readonly outOfStockCount = signal(0);

  readonly recentOrders = signal<Order[]>([]);

  readonly lowStockProducts = signal<Inventory[]>([]);

  readonly userName = computed(() =>
    this.authService.currentUser()?.firstName ?? ''
  );

  // ========================================
  // Lifecycle
  // ========================================

  ngOnInit(): void {

    this.loadDashboard();

  }

  // ========================================
  // Dashboard Data
  // ========================================

  loadDashboard(): void {

    this.isLoading.set(true);
    this.errorMessage.set(null);

    const ordersRequest = this.isAdmin()
      ? this.loadAllOrders()
      : of({
          orders: [] as Order[],
          totalCount: 0
        });

    forkJoin({

      products: this.productService.getAdminProducts({
        pageNumber: 1,
        pageSize: 1
      }),

      lowStock: this.inventoryService.getInventories({
        pageNumber: 1,
        pageSize: 5,
        isLowStock: true
      }),

      outOfStock: this.inventoryService.getInventories({
        pageNumber: 1,
        pageSize: 1,
        isOutOfStock: true
      }),

      orderData: ordersRequest

    })
      .pipe(
        finalize(() => this.isLoading.set(false))
      )
      .subscribe({

        next: ({
          products,
          lowStock,
          outOfStock,
          orderData
        }) => {

          this.totalProducts.set(
            products.totalCount
          );

          this.lowStockCount.set(
            lowStock.totalCount
          );

          this.outOfStockCount.set(
            outOfStock.totalCount
          );

          this.lowStockProducts.set(
            lowStock.items
          );

          this.totalOrders.set(
            orderData.totalCount
          );

          const orders = orderData.orders;

          const revenue = orders
            .filter(order =>
              [
                'Paid',
                'Processing',
                'Shipped',
                'Delivered'
              ].includes(order.status)
            )
            .reduce(
              (sum, order) => sum + order.totalAmount,
              0
            );

          this.totalRevenue.set(revenue);

          const sortedOrders = [...orders].sort(
            (a, b) =>
              new Date(b.createdAt).getTime() -
              new Date(a.createdAt).getTime()
          );

          this.recentOrders.set(
            sortedOrders.slice(0, 5)
          );

        },

        error: error => {

          const detail = error.error?.detail;

          this.errorMessage.set(
            typeof detail === 'string'
              ? detail
              : 'Unable to load dashboard statistics.'
          );

        }

      });

  }

  // ========================================
  // Load All Order Pages
  // ========================================

  private loadAllOrders(): Observable<{
    orders: Order[];
    totalCount: number;
  }> {

    const pageSize = 50;

    return this.orderService
      .getAdminOrders({
        pageNumber: 1,
        pageSize: pageSize
      })
      .pipe(

        switchMap(firstPage => {

          if (firstPage.totalPages <= 1) {

            return of({
              orders: firstPage.items,
              totalCount: firstPage.totalCount
            });

          }

          const requests = Array.from(
            { length: firstPage.totalPages - 1 },
            (_, index) =>
              this.orderService.getAdminOrders({
                pageNumber: index + 2,
                pageSize: firstPage.pageSize
              })
          );

          return forkJoin(requests).pipe(

            map(pages => ({

              orders: [
                ...firstPage.items,
                ...pages.flatMap(page => page.items)
              ],

              totalCount: firstPage.totalCount

            }))

          );

        })

      );

  }

}