import { Component } from '@angular/core';
import { RouterLink } from '@angular/router';

import {
  LucideAngularModule,
  ArrowUpRight,
  ArrowDown
} from 'lucide-angular';

@Component({
  selector: 'app-hero',
  imports: [
    RouterLink,
    LucideAngularModule
  ],
  templateUrl: './hero.html',
  styleUrl: './hero.scss'
})
export class Hero {
  readonly ArrowIcon = ArrowUpRight;
  readonly ScrollIcon = ArrowDown;

  scrollToNextSection(): void {
    document
      .getElementById('brand-benefits')
      ?.scrollIntoView({ behavior: 'smooth' });
  }
}