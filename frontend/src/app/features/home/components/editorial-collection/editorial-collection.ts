import { Component } from '@angular/core';
import { RouterLink } from '@angular/router';

import {
  LucideAngularModule,
  ArrowUpRight
} from 'lucide-angular';

@Component({
  selector: 'app-editorial-collection',
  imports: [
    RouterLink,
    LucideAngularModule
  ],
  templateUrl: './editorial-collection.html',
  styleUrl: './editorial-collection.scss'
})
export class EditorialCollection {
  readonly ArrowIcon = ArrowUpRight;

  readonly collection = {
    label: 'THE EDITORIAL — 01',
    title: 'The art of',
    accentTitle: 'slow living.',
    description:
      'Discover a considered collection of timeless pieces, natural textures and warm tones. Designed to make everyday moments feel extraordinary.',
    imageUrl:
      'https://images.unsplash.com/photo-1600607687920-4e2a09cf159d?auto=format&fit=crop&w=1600&q=85',
    imageAlt: 'Warm contemporary interior with natural materials',
    buttonText: 'Explore the collection',
    route: '/catalog'
  };
}