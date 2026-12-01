import { ComponentFixture, TestBed } from '@angular/core/testing';

import { BrandBenefits } from './brand-benefits';

describe('BrandBenefits', () => {
  let component: BrandBenefits;
  let fixture: ComponentFixture<BrandBenefits>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [BrandBenefits]
    })
    .compileComponents();

    fixture = TestBed.createComponent(BrandBenefits);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
