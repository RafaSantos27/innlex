import {
  ChangeDetectorRef,
  Component,
  OnInit
} from '@angular/core';
import { ProgressBarModule } from 'primeng/progressbar';
import { ProgressSpinnerModule } from 'primeng/progressspinner';
import { CommonModule } from '@angular/common';
import { LoaderService } from '../service/loader.service';

@Component({
  selector: 'app-loader',
  standalone: true,
  imports: [CommonModule, ProgressBarModule, ProgressSpinnerModule ],
  templateUrl: 'loader.component.html',
  styleUrl: 'loader.component.scss'
})
export class LoaderComponent implements OnInit {

  public showLoader = true;

  constructor(private loaderService: LoaderService, private cdRef: ChangeDetectorRef) {

  }

  ngOnInit(): void {
    this.loaderService.loader().subscribe(status => {
      this.showLoader = status === true;
      this.cdRef.detectChanges();
    })
  }
}
