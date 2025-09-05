import { Component, computed, DestroyRef, effect, inject, OnInit, signal } from '@angular/core';
import { interval, map, Observable } from 'rxjs';
import { toObservable, toSignal } from '@angular/core/rxjs-interop';

@Component({
  selector: 'app-root',
  standalone: true,
  templateUrl: './app.component.html'
})

export class AppComponent implements OnInit {

  clickCount = signal(0); // Converting this signal to observable
  clickCount$ = toObservable(this.clickCount);
  private destroyRef = inject(DestroyRef);
  interval = signal(0);
  doubleInterval = computed(() => this.interval() * 2);
  interval$ = interval(1000); // Converting this observable to signal
  intervalSignal = toSignal(this.interval$, {initialValue: 0});
  // Creating observable
  customInterval$ = new Observable((subscriber) => {
    let timesExecuted = 0;
    const interval = setInterval(()=> {
      if(timesExecuted > 3) {
        clearInterval(interval);
        subscriber.complete();
        return;
      }
      console.log('Emitting new value ...')
      subscriber.next({message: 'New value'});
      timesExecuted++;
    }, 1000);
  })

  constructor(){
    // effect(()=> {
    //   console.log(`Clicked button ${this.clickCount()} times.`)
    // });
  }

  ngOnInit(): void {

    // setInterval(()=> {
    //   this.interval.update((prevCount) => prevCount + 1);
    // }, 1000)

    // Every 1 second a value is produced
    // const subscription = interval(1000).pipe(
    //   map((val)=>val*2)
    // ).subscribe({
    //   next: (val) => console.log(val),
    // });

    const subscription = this.clickCount$.subscribe({
      next: (val) => console.log(`Clicked button ${this.clickCount()} times.`)
    });

    // custom interval subscription
    this.customInterval$.subscribe({
      next: (val) => console.log(val),
      complete: () => console.log(`COMPLETED!`),
      error: (err) => console.log(err),
    });

    this.destroyRef.onDestroy(()=>{
      subscription.unsubscribe();
    });


  }

  onClick() {
    this.clickCount.update((prevCount) => prevCount + 1);
  }
}
