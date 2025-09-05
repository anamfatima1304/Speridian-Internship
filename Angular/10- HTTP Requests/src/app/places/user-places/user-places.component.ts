import { Component, DestroyRef, inject, OnInit, signal } from '@angular/core';

import { PlacesContainerComponent } from '../places-container/places-container.component';
import { PlacesComponent } from '../places.component';
import { Place } from '../place.model';
import { PlacesService } from '../places.service';

@Component({
  selector: 'app-user-places',
  standalone: true,
  templateUrl: './user-places.component.html',
  styleUrl: './user-places.component.css',
  imports: [PlacesContainerComponent, PlacesComponent],
})
export class UserPlacesComponent implements OnInit {

    // places = signal<Place[] | undefined>(undefined);
  
    // Adding fallback for delay
    isFetching = signal(false);
  
    private placesService = inject(PlacesService);
    private destroyRef = inject(DestroyRef);
    error = signal<string | null>(null);
    places = this.placesService.loadedUserPlaces;
  
    // constructor(private httpClient: HttpClient) {}
  
    ngOnInit() {
      this.isFetching.set(true);
      const Subscription = this.placesService.loadUserPlaces()
        .subscribe(
        {
          error: (error: Error) => {
            this.error.set(error.message);
          },
          complete: () => {
            this.isFetching.set(false);
          }
          
  
          // next: ((event) => {
          //   console.log(event);
          // })
        });
  
        this.destroyRef.onDestroy(() => {
          Subscription.unsubscribe();
        })
    }

    onRemovePlace (place: Place) {
      const Subscription = this.placesService.removeUserPlace(place).subscribe();
      
      this.destroyRef.onDestroy(() => {
          Subscription.unsubscribe();
      });
    
    }
  
}
