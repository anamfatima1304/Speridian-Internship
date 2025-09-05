import { Component, DestroyRef, inject, OnInit } from '@angular/core';
import { AbstractControl, FormControl, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { debounceTime, of } from 'rxjs';

// Custom Validator
function mustContainQuestionMark(control: AbstractControl){
  if(control.value.includes('?')){
    return null;
  }

  return { doesNotContainQuestionMark: true}
}

// Custom Async Validator
function emailIsunique(control: AbstractControl){
  if(control.value !== 'test@example.com'){
    return of(null);
  }

  // of returns an onservable
  return of({ notUnique : true})
}

// Pre Populating the Form
let initialEmail = '';
const savedForm = window.localStorage.getItem('saved-login-form');
if(savedForm){
  const loadedFormData = JSON.parse(savedForm);
  initialEmail = loadedFormData.email;
}

@Component({
  selector: 'app-login',
  standalone: true,
  templateUrl: './login.component.html',
  styleUrl: './login.component.css',
  imports : [ReactiveFormsModule]
})

export class LoginComponent implements OnInit{

  destryref = inject(DestroyRef);
  // Creating Form Entities
  form = new FormGroup ({
    email: new FormControl(initialEmail, {
      validators: [Validators.email, Validators.required],
      asyncValidators: [emailIsunique]
    }),
    password: new FormControl('', {
      validators: [Validators.minLength(6), Validators.required, mustContainQuestionMark],
    }),
  });

  get emailIsinvalid(){
    return this.form.controls.email.touched && 
    this.form.controls.email.dirty && this.form.controls.email.invalid;
  }

  get passwordIsinvalid() {
    return this.form.controls.password.touched && 
    this.form.controls.password.dirty && this.form.controls.password.invalid;
  }

  ngOnInit(): void {

    // const savedForm = window.localStorage.getItem('saved-login-form');

    //   if(savedForm) {
    //     const loadedFormData = JSON.parse(savedForm);
    //     const savedEmail = loadedFormData.email;
    //     this.form.patchValue({
    //       email: savedEmail,
    //     })
    //   }

    const subscription = this.form.valueChanges.pipe(debounceTime(500)).subscribe({
      next: value => {
        window.localStorage.setItem('saved-login-form',
        JSON.stringify({email: value.email})
    )}
  });
    this.destryref.onDestroy(()=> subscription.unsubscribe());
    
  }

  onSubmit() {
    // console.log(this.form);
    const enteredEmail = this.form.value.email;
    const enteredpassword = this.form.value.password;

    console.log(enteredEmail, enteredpassword);
  }

}