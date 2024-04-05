import { ComponentFixture, TestBed } from '@angular/core/testing';

import { HotelSpacesComponent } from './hotel-spaces.component';

describe('HotelSpacesComponent', () => {
  let component: HotelSpacesComponent;
  let fixture: ComponentFixture<HotelSpacesComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [ HotelSpacesComponent ]
    })
    .compileComponents();

    fixture = TestBed.createComponent(HotelSpacesComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
