import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, Validators, ReactiveFormsModule } from '@angular/forms';
import { HttpClientModule } from '@angular/common/http';
import { TarjetaService } from './tarjeta.service';
import { ToastService } from '../toast.service';

@Component({
  selector: 'app-tarjeta-credito',
  standalone: true,
  imports: [CommonModule, HttpClientModule, ReactiveFormsModule],
  templateUrl: './tarjeta-credito.html',
  styleUrls: ['./tarjeta-credito.scss'],
})
export class TarjetaCredito implements OnInit {

  form: FormGroup;
  listaTarjetas: any[] = [];
  loading: boolean = false;

  editMode: boolean = false;
  tarjetaEditando: any = null;

  constructor(
    private fb: FormBuilder,
    private tarjetaService: TarjetaService,
    public toastService: ToastService
  ) {

    this.form = this.fb.group({
      titular: ['', [
        Validators.required,
        Validators.pattern("^[a-zA-ZáéíóúÁÉÍÓÚñÑüÜ'\\-\\s]+$")
      ]],
      numeroTarjeta: ['', [
        Validators.required,
        Validators.pattern('^[0-9]{16}$')
      ]],
      fechaExpiracion: ['', [
        Validators.required,
        Validators.pattern('^(0[1-9]|1[0-2])\\/([0-9]{2})$')
      ]],
      cvv: ['', [
        Validators.required,
        Validators.pattern('^[0-9]{3}$')
      ]],
    });
  }

  ngOnInit(): void {
    this.getTarjetas();
  }


  getTarjetas() {
    this.loading = true;
    this.tarjetaService.getTarjetas().subscribe({
      next: (data) => {
        this.listaTarjetas = data;
        this.loading = false;
      },
      error: () => {
        this.loading = false;
        this.toastService.show('Error al obtener tarjetas', 'error');
      }
    });
  }

  
  agregarTarjeta() {

    const tarjeta = this.form.value;

    if (this.editMode && this.tarjetaEditando) {
      this.tarjetaService.updateTarjeta(this.tarjetaEditando.id, tarjeta).subscribe(() => {
        this.toastService.show('Tarjeta actualizada');
        this.editMode = false;
        this.tarjetaEditando = null;
        this.form.reset();
        this.getTarjetas();
      });
      return;
    }

    this.tarjetaService.addTarjeta(tarjeta).subscribe(() => {
      this.toastService.show('Tarjeta agregada exitosamente');
      this.form.reset();
      this.getTarjetas();
    });
  }

  editarTarjeta(tarjeta: any) {
    this.editMode = true;
    this.tarjetaEditando = tarjeta;

    this.form.patchValue({
      titular: tarjeta.titular,
      numeroTarjeta: tarjeta.numeroTarjeta,
      fechaExpiracion: tarjeta.fechaExpiracion,
      cvv: tarjeta.cvv
    });
  }

  cancelEdit() {
    this.editMode = false;
    this.tarjetaEditando = null;
    this.form.reset();
  }

 
  eliminarTarjeta(tarjeta: any) {
    if (!confirm('¿Seguro que deseas eliminar esta tarjeta?')) return;

    this.tarjetaService.deleteTarjeta(tarjeta.id).subscribe(() => {
      this.toastService.show('Tarjeta eliminada');
      this.getTarjetas();
    });
  }
}
