import { Component, EventEmitter, Input, model, Output  } from '@angular/core';

@Component({
  selector: 'app-rect',
  standalone: true,
  imports: [],
  templateUrl: './rect.component.html',
  styleUrls: ['./rect.component.css']
})
export class RectComponent {
  // Todo: Implement custom two-way binding
  // @Input() size!: {width: string, height:string};
  // @Output() sizeChange = new EventEmitter<{width: string, height:string}>;


  // Making Two way Binding Easy
  size = model.required<{width: string, height:string}>();

  onReset() {
    // ...
    this.size.set({
      width: '200', 
      height:'100'
    });
  }
}
