import { NgFor } from '@angular/common';
import { Component, signal, computed, effect } from '@angular/core';

@Component({
  selector: 'app-signals',
  templateUrl: './signals.component.html',
  standalone: true,
  imports: [NgFor],
})
export class SignalsComponent {
  actions= signal<string []>([]);
  counter = signal(0);
  doubleCounter = computed(()=> this.counter()*2)

  constructor () {
    effect(() => console.log(this.counter()));
  }


  
  increment() {
    this.counter.update((oldval) => oldval + 1);
    this.actions.mutate((oldval) => oldval.push('INCREMENT'))
    // this.actions.push('INCREMENT');
  }

  decrement() {
    this.counter.update((oldval) => oldval - 1);
    this.actions.update((oldval) => [...oldval, 'DECREMENT'])
    
  }
}
