import { Injectable } from '@angular/core';
import { BehaviorSubject, Observable } from 'rxjs';

@Injectable({
  providedIn: 'root',
})
export class LoaderService {
  private count = 0;
  private loader$ = new BehaviorSubject<boolean>(false);

  constructor() {}

  loader = (): Observable<boolean> => this.loader$.asObservable();

  requestStarted() {
    if (++this.count === 1) this.loader$.next(true);
  }

  requestEnded() {
    if (this.count === 0 || --this.count === 0) this.loader$.next(false);
  }

  resetLoader() {
    this.count = 0;
    this.loader$.next(false);
  }
}
