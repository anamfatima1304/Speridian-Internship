import { CommonModule } from '@angular/common';
import { Component, OnInit } from '@angular/core';
import { HealthTest } from '../../Shared/Interfaces/Tests.interface';
import { HealthcareTest } from '../../Data/tests.service';

@Component({
  selector: 'app-service-page',
  imports: [CommonModule],
  templateUrl: './service-page.html',
  styleUrl: './service-page.css'
})
export class ServicePage implements OnInit{

  healthcareTests : HealthTest[] = [];

  constructor (private testService: HealthcareTest) {}

  ngOnInit(): void {
    this.healthcareTests = this.testService.healthcareTests;
  }
}
