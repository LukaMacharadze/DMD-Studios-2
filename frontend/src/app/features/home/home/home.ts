import { Component } from '@angular/core';

import { Hero } from '../components/hero/hero';
import { BrandBenefits } from '../components/brand-benefits/brand-benefits';
import { ShopByCategory } from '../components/shop-by-category/shop-by-category';
import { FeaturedProducts } from '../components/featured-products/featured-products';
import { EditorialCollection } from '../components/editorial-collection/editorial-collection';
import { BrandStory } from '../components/brand-story/brand-story';

import { ScrollReveal } from '../../../shared/directives/scroll-reveal';

@Component({
  selector: 'app-home',
  imports: [
    Hero,
    BrandBenefits,
    ShopByCategory,
    FeaturedProducts,
    EditorialCollection,
    BrandStory,
    ScrollReveal
  ],
  templateUrl: './home.html',
  styleUrl: './home.scss'
})
export class Home {}