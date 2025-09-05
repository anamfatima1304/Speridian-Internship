import { ChangeDetectionStrategy, ChangeDetectorRef, Component, DestroyRef, inject, OnInit } from '@angular/core';
import { MessagesService } from '../messages.service';
import { AsyncPipe } from '@angular/common';

@Component({
  selector: 'app-messages-list',
  standalone: true,
  imports: [],
  templateUrl: './messages-list.component.html',
  styleUrl: './messages-list.component.css',
  changeDetection: ChangeDetectionStrategy.OnPush, 
})
export class MessagesListComponent{

  private messageService = inject(MessagesService);

  messages = this.messageService.allMessages;

  ////////////// Using change detector ref
  // private cdref = inject(ChangeDetectorRef);
  // messages : string[] = [];
  // private destroyRef = inject(DestroyRef);

  // ngOnInit(): void {
  //   const subscription = this.messageService.messages$.subscribe((messages)=> {
  //     this.messages = messages;
  //     this.cdref.markForCheck();
  //   });

  //   this.destroyRef.onDestroy(() => {
  //     subscription.unsubscribe(); 
  //   });
  // }

  
   ////////////// Using ALternative way
  //  messages$ = this.messageService.messages$;

  get debugOutput() { 
    console.log('[MessagesList] "debugOutput" binding re-evaluated.');
    return 'MessagesList Component Debug Output';
  }
}
