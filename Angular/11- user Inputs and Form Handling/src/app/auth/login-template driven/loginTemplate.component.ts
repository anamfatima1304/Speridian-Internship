import { afterNextRender, Component, DestroyRef, inject, viewChild } from '@angular/core';
import { FormsModule, NgForm } from '@angular/forms';
import { debounceTime } from 'rxjs';

@Component({
  selector: 'app-login-template',
  standalone: true,
  templateUrl: './loginTemplate.component.html',
  styleUrl: './loginTemplate.component.css',
  imports: [FormsModule]
})

export class LoginComponentTemplate {

  private form = viewChild.required<NgForm>('form');
  private destroyRef = inject(DestroyRef);

  constructor () {
    // when component renders for the first time
    afterNextRender(() => {
      const savedForm = window.localStorage.getItem('saved-login-form');

      if(savedForm) {
        const loadedFormData = JSON.parse(savedForm);
        const savedEmail = loadedFormData.email;
        // Ensures that the form is loaded 
        setTimeout(() => {
          this.form().controls['email'].setValue(savedEmail);
        }, 1);
      }

      const subscription = this.form().valueChanges?.pipe(debounceTime(500))
      .subscribe({
        next: (value) => window.localStorage.setItem('saved-login-form',
          JSON.stringify({email: value.email, password: value.password})
        )
      });

      this.destroyRef.onDestroy(() => subscription?.unsubscribe());
    }); 
  }




  onSubmit (formData: NgForm) {
    // console.log(formData);
    if(formData.form.invalid){
      return;
    }

    const enteredEmail = formData.form.value.email;
    const enteredPassword = formData.form.value.password;

    console.log(enteredEmail, enteredPassword); 
  }
}
