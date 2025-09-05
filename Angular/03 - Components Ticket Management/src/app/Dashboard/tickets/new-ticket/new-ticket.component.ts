import { afterNextRender, afterRender, AfterViewInit, Component, ElementRef, output, viewChild, ViewChild } from '@angular/core';
import { ControlComponent } from "../../../shared/control/control.component";
import { ButtonComponent } from '../../../shared/button/button.component';
import { FormsModule } from '@angular/forms';

@Component({
  selector: 'app-new-ticket',
  standalone: true,
  imports: [ControlComponent, ButtonComponent, FormsModule],
  templateUrl: './new-ticket.component.html',
  styleUrls: ['./new-ticket.component.css']
})
export class NewTicketComponent implements AfterViewInit {

  // Getting template variables without passing them (form) using ViewChild

  // @ViewChild('form') form?: ElementRef<HTMLFormElement>;   // Wait until after viewinit is hit or any other method using it
  private form = viewChild<ElementRef<HTMLFormElement>>('form'); // Also enabled on ngonInit

  EnteredTitle = '';
  EnteredText = '';

  constructor (){

    // refers to the whole application not only in the given component
    afterRender (() => {
      console.log('After Render');
    })

    afterNextRender (() => {
      console.log('After Next Render');
    })
  }


  ngAfterViewInit(): void {
    // Elements being selected by View Child
    console.log('After View init');
    console.log(this.form()?.nativeElement.reset());
  }

  // Emitting Event
  add = output<{title: string; text: string}>();
  
  onSubmit() {
   this.add.emit({title: this.EnteredTitle, text: this.EnteredText})
    // this.form()?.nativeElement.reset(); 
    this.EnteredTitle = '';
    this.EnteredText = '';
  }

  
}
