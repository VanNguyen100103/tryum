import { Component, computed, inject, OnInit, signal } from '@angular/core';
import { Router, RouterLink, RouterLinkActive, RouterOutlet } from '@angular/router';
import { AuthService } from '../core/services/auth.service';
import { AssistantChatComponent } from '../shared/assistant-chat/assistant-chat.component';

@Component({
  selector: 'app-layout',
  imports: [RouterLink, RouterLinkActive, RouterOutlet, AssistantChatComponent],
  templateUrl: './app-layout.component.html',
  styleUrl: './app-layout.component.scss',
})
export class AppLayoutComponent implements OnInit {
  private readonly router = inject(Router);
  private readonly auth = inject(AuthService);

  protected readonly user = this.auth.user;
  protected readonly initials = this.auth.initials;
  protected readonly shopName = computed(() => this.auth.user()?.tenantName ?? '');
  protected readonly openMenu = signal('');
  protected readonly theme = signal<'blue' | 'indigo' | 'teal'>('blue');
  protected readonly legacyInterface = signal(false);

  ngOnInit(): void {
    try {
      const theme = localStorage.getItem('tryum-theme');
      if (theme === 'indigo' || theme === 'teal') this.theme.set(theme);
      this.legacyInterface.set(localStorage.getItem('tryum-legacy-interface') === 'true');
    } catch {
      // Preferences remain usable for this session if browser storage is unavailable.
    }
  }

  protected isActive(route: string): boolean {
    const url = this.router.url;
    return url === route || url.startsWith(route + '/');
  }

  protected toggleMenu(name: string): void {
    this.openMenu.update((current) => (current === name ? '' : name));
  }

  protected closeMenu(): void {
    this.openMenu.set('');
  }

  protected setTheme(theme: 'blue' | 'indigo' | 'teal'): void {
    this.theme.set(theme);
    try { localStorage.setItem('tryum-theme', theme); } catch { /* Keep the in-memory choice. */ }
    this.closeMenu();
  }

  protected toggleLegacyInterface(): void {
    const enabled = !this.legacyInterface();
    this.legacyInterface.set(enabled);
    try { localStorage.setItem('tryum-legacy-interface', String(enabled)); } catch { /* Keep the in-memory choice. */ }
    this.closeMenu();
  }

  protected logout(): void {
    this.auth.logout().subscribe({
      next: () => void this.router.navigate(['/auth/login']),
      error: () => {
        this.auth.clearSession();
        void this.router.navigate(['/auth/login']);
      },
    });
  }
}

