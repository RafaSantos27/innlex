import { Injectable } from '@angular/core';
import { environment } from './../../environments/environment';

@Injectable({
  providedIn: 'root',
})
export class LocalStorageService {
  constructor() {}

  setItem = (key: string, value: any) =>
    localStorage.setItem(
      `${environment.storagePrefix}${key}`,
      JSON.stringify(value)
    );

  getItem(key: string) {
    const value = localStorage.getItem(`${environment.storagePrefix}${key}`);

    if (value == null || value == undefined) return null;

    return JSON.parse(value);
  }

  removeItem = (key: string) =>
    localStorage.removeItem(`${environment.storagePrefix}${key}`);

  testLocalStorage(): void {
    const testValue = 'testValue';
    const testKey = 'testKey';
    let retrievedValue: string | null;
    const errorMessage = 'localStorage did not return expected value';

    this.setItem(testKey, testValue);
    retrievedValue = this.getItem(testKey);
    this.removeItem(testKey);

    if (retrievedValue !== testValue) throw new Error(errorMessage);
  }
}
