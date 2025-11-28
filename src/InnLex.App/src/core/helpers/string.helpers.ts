export class StringHelper {
  
  static getComponentName(name: string): string {
    return name.replace("Component", "").replace("_", "").toUpperCase();
  }

}
