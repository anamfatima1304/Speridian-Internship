import { Component , contentChild, ContentChild, ElementRef, HostBinding, HostListener, inject, Input, input, ViewEncapsulation, AfterContentInit} from '@angular/core';

@Component({
  selector: 'app-control',
  standalone: true,
  imports: [],
  templateUrl: './control.component.html',
  styleUrl: './control.component.css',
  encapsulation: ViewEncapsulation.None,
  host : {
    class : 'control', 
    '(click)' : 'onClick()'
  }
})
export class ControlComponent implements AfterContentInit{
  // @HostBinding('class') className = 'control'; // Discouraged
  // @HostListener('click') onClick(){
  //   console.log('Clicked');
  // }

  label = input.required<string>();
  private el = inject(ElementRef);
  // @ContentChild('input') private control? : ElementRef<HTMLInputElement | HTMLTextAreaElement>;
  private control? = contentChild<ElementRef<HTMLInputElement | HTMLTextAreaElement>>;

  ngAfterContentInit(): void {
    // Elements being selected by Content Child
    console.log('After Content init');
    console.log(this.control);
  }

  onClick(){
    console.log('Clicked');
    // console.log(this.el);
    console.log(this.control);
  }
}
