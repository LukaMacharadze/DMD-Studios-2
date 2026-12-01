import { Component } from '@angular/core';

import {
  LucideAngularModule,
  Truck,
  Armchair,
  ShieldCheck,
  Headphones
} from 'lucide-angular';

@Component({
  selector: 'app-brand-benefits',
  imports: [LucideAngularModule],
  templateUrl: './brand-benefits.html',
  styleUrl: './brand-benefits.scss'
})
export class BrandBenefits {
  readonly benefits = [
    {
      icon: Truck,
      title: 'Nationwide delivery',
      description: 'Delivery across Georgia'
    },
    {
      icon: Armchair,
      title: 'Timeless design',
      description: 'Made for everyday living'
    },
    {
      icon: ShieldCheck,
      title: 'Convenient checkout',
      description: 'A simple shopping experience'
    },
    {
      icon: Headphones,
      title: 'Customer care',
      description: 'Here to help you'
    }
  ];
}