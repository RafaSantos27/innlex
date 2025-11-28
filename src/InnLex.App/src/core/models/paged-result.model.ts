export class PagedResult<T> {
  list: T[];
  totalResults: number;

  constructor() {
    this.list = [];
    this.totalResults = 0;
  }
}
