import { ComponentFixture, TestBed } from '@angular/core/testing';

import { EditorialCollection } from './editorial-collection';

describe('EditorialCollection', () => {
  let component: EditorialCollection;
  let fixture: ComponentFixture<EditorialCollection>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [EditorialCollection]
    })
    .compileComponents();

    fixture = TestBed.createComponent(EditorialCollection);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
