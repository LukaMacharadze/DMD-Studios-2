import {
  Directive,
  ElementRef,
  Renderer2,
  AfterViewInit,
  OnDestroy,
  inject,
  input
} from '@angular/core';

@Directive({
  selector: '[appScrollReveal]',
  standalone: true
})
export class ScrollReveal implements AfterViewInit, OnDestroy {
  private readonly element = inject(ElementRef<HTMLElement>);
  private readonly renderer = inject(Renderer2);

  readonly revealDelay = input(0);

  private observer: IntersectionObserver | null = null;

  ngAfterViewInit(): void {
    const prefersReducedMotion = window.matchMedia(
      '(prefers-reduced-motion: reduce)'
    ).matches;

    if (
      prefersReducedMotion ||
      typeof IntersectionObserver === 'undefined'
    ) {
      return;
    }

    const nativeElement = this.element.nativeElement;

    this.renderer.setStyle(
      nativeElement,
      '--reveal-delay',
      `${this.revealDelay()}ms`,
      2
    );

    this.renderer.addClass(
      nativeElement,
      'scroll-reveal'
    );

    this.observer = new IntersectionObserver(
      (entries) => {
        entries.forEach((entry) => {
          if (entry.isIntersecting) {
            this.renderer.addClass(
              nativeElement,
              'is-revealed'
            );

            this.observer?.unobserve(nativeElement);
          }
        });
      },
      {
        threshold: 0.08,
        rootMargin: '0px 0px -20px 0px'
      }
    );

    this.observer.observe(nativeElement);
  }

  ngOnDestroy(): void {
    this.observer?.disconnect();
    this.observer = null;
  }
}