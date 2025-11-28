export class DateHelper {
  
  static currentDateWithoutHour(): Date {
    const currentDate = new Date();

    return new Date(currentDate.getFullYear(), currentDate.getMonth(), currentDate.getDate());
  }

  static removerHourFromDate(date: Date): Date {
    return new Date(date.getFullYear(), date.getMonth(), date.getDate());
  }

}
