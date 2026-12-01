import { Component } from '@angular/core';
import { RouterLink } from '@angular/router';

import {
  LucideAngularModule,
  ArrowUpRight,
  MapPin
} from 'lucide-angular';

@Component({
  selector: 'app-footer',
  imports: [
    RouterLink,
    LucideAngularModule
  ],
  templateUrl: './footer.html',
  styleUrl: './footer.scss'
})
export class Footer {
  readonly ArrowIcon = ArrowUpRight;
  readonly LocationIcon = MapPin;

  readonly currentYear = new Date().getFullYear();

  readonly exploreLinks = [
    { label: 'Shop all', path: '/catalog' },
    { label: 'Collections', path: '/collections' },
    { label: 'About us', path: '/about' }
  ];

  readonly customerLinks = [
    { label: 'My account', path: '/account' },
    { label: 'My orders', path: '/orders' },
    { label: 'Wishlist', path: '/wishlist' },
    { label: 'Contact', path: '/contact' }
  ];
}