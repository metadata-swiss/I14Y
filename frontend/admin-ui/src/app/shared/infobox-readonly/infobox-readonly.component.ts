import {Component, inject, OnDestroy, OnInit} from '@angular/core';
import {Observable, of, Subject, takeUntil} from 'rxjs';
import {AllowActionService} from 'src/app/services/allow.action.service';

@Component({
	selector: 'app-infobox-readonly',
	templateUrl: './infobox-readonly.component.html',
	standalone: false
})
export class InfoboxReadOnlyComponent implements OnInit, OnDestroy {
	readonly$: Observable<boolean> = of(false);

	private readonly unsubscribe$ = new Subject();

	private readonly allowActionService = inject(AllowActionService);

	ngOnInit(): void {
		this.readonly$ = this.allowActionService.readonly$.pipe(takeUntil(this.unsubscribe$));
	}

	ngOnDestroy() {
		this.unsubscribe$.next(1);
		this.unsubscribe$.complete();
	}
}
