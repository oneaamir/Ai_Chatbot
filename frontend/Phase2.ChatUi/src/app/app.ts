import { HttpClient } from '@angular/common/http';
import { Component, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';

type ChatResponse = {
  response: string;
};

@Component({
  selector: 'app-root',
  imports: [FormsModule],
  templateUrl: './app.html',
  styleUrl: './app.css'
})
export class App {
  protected readonly message = signal('Explain what an API is in two beginner-friendly sentences.');
  protected readonly assistantResponse = signal('');
  protected readonly errorMessage = signal('');
  protected readonly isLoading = signal(false);

  private readonly apiUrl = 'http://localhost:5071/api/chat';

  constructor(private readonly http: HttpClient) {}

  protected sendMessage(): void {
    const cleanMessage = this.message().trim();

    if (!cleanMessage) {
      this.errorMessage.set('Enter a message before sending.');
      this.assistantResponse.set('');
      return;
    }

    this.isLoading.set(true);
    this.errorMessage.set('');
    this.assistantResponse.set('');

    this.http.post<ChatResponse>(this.apiUrl, { message: cleanMessage }).subscribe({
      next: (result) => {
        this.assistantResponse.set(result.response);
        this.isLoading.set(false);
      },
      error: () => {
        this.errorMessage.set('The backend API did not return an answer. Check that it is running and has OPENAI_API_KEY set.');
        this.isLoading.set(false);
      }
    });
  }
}
