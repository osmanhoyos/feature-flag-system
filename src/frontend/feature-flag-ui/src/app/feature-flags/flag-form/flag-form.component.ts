import { Component, OnInit } from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { FeatureFlagService } from '../../core/services/feature-flag.service';

@Component({
  selector: 'app-flag-form',
  templateUrl: './flag-form.component.html',
  styleUrls: ['./flag-form.component.scss']
})
export class FlagFormComponent implements OnInit {
  form!: FormGroup;
  isEdit = false;
  flagId: string | null = null;

  constructor(
    private fb: FormBuilder,
    private flagService: FeatureFlagService,
    private route: ActivatedRoute,
    private router: Router
  ) {}

  ngOnInit() {
    this.form = this.fb.group({
      name: ['', Validators.required],
      key: ['', Validators.required],
      description: [''],
      isActive: [true]
    });

    this.flagId = this.route.snapshot.paramMap.get('id');
    
    if (this.flagId) {
      this.isEdit = true;
      this.flagService.getById(this.flagId).subscribe((response: any) => {
        this.form.patchValue(response.data || response);
      });
    }
  }

  save() {
    if (this.form.invalid) {
      return;
    }

    const data = this.form.value;
    const request = this.isEdit && this.flagId
      ? this.flagService.update(this.flagId, data)
      : this.flagService.create(data);
    request.subscribe(() => {
      this.router.navigate(['/flags/list']);
    });
  }
}
