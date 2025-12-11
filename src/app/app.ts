import { Component, signal } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { TarjetaCredito } from "./tarjeta-credito/tarjeta-credito";

@Component({
  selector: 'app-root',
  imports: [RouterOutlet, TarjetaCredito],
  templateUrl: './app.html',
  styleUrl: './app.scss'
})
export class App {
  title = 'tarjeta';
}
