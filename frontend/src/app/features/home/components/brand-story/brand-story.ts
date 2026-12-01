import { Component } from '@angular/core';
import { RouterLink } from '@angular/router';

import {
  LucideAngularModule,
  ArrowUpRight
} from 'lucide-angular';

@Component({
  selector: 'app-brand-story',
  imports: [
    RouterLink,
    LucideAngularModule
  ],
  templateUrl: './brand-story.html',
  styleUrl: './brand-story.scss'
})
export class BrandStory {
  readonly ArrowIcon = ArrowUpRight;

  readonly story = {
    label: 'OUR PHILOSOPHY',

    title: 'More than furniture.',

    accentTitle: 'A way of living.',

    firstParagraph:
      'At DMD Studios, we believe that a home is more than a place. It is a reflection of who we are, how we live and what we value.',

    secondParagraph:
      'Our approach brings together thoughtful design, timeless aesthetics and everyday functionality. We believe the most meaningful spaces are the ones that feel truly yours.',

    imageUrl:
      'https://images.unsplash.com/photo-1600210492493-0946911123ea?auto=format&fit=crop&w=1200&q=85',

    imageAlt:
      'Thoughtfully designed contemporary living space',

    buttonText: 'Discover our story',

    route: '/about'
  };

  readonly values = [
    {
      number: '01',
      title: 'Timeless design'
    },
    {
      number: '02',
      title: 'Thoughtful details'
    },
    {
      number: '03',
      title: 'Everyday comfort'
    }
  ];
}