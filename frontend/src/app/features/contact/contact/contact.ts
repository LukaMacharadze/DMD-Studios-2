import { Component } from '@angular/core';
import { RouterLink } from '@angular/router';

import {
  LucideAngularModule,
  Mail,
  Phone,
  MapPin,
  Clock
} from 'lucide-angular';

@Component({
  selector: 'app-contact',
  imports: [
    RouterLink,
    LucideAngularModule
  ],
  templateUrl: './contact.html',
  styleUrl: './contact.scss'
})
export class Contact {

  readonly MailIcon = Mail;
  readonly PhoneIcon = Phone;
  readonly LocationIcon = MapPin;
  readonly ClockIcon = Clock;

}