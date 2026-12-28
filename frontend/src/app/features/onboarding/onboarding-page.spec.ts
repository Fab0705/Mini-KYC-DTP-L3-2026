import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { API_ENDPOINTS } from '../../core/api.config';
import { OnboardingPage } from './onboarding-page';

describe('OnboardingPage', () => {
  let fixture: ComponentFixture<OnboardingPage>;
  let http: HttpTestingController;
  let page: HTMLElement;

  beforeEach(async () => {
    // jsdom does not implement object URLs.
    URL.createObjectURL = () => 'blob:preview';
    URL.revokeObjectURL = () => undefined;

    TestBed.configureTestingModule({
      providers: [
        provideHttpClient(),
        provideHttpClientTesting(),
        { provide: API_ENDPOINTS, useValue: { onboardings: '/api/onboardings' } },
      ],
    });
    fixture = TestBed.createComponent(OnboardingPage);
    http = TestBed.inject(HttpTestingController);
    page = fixture.nativeElement;
    await fixture.whenStable();
  });

  afterEach(() => http.verify());

  const button = () => page.querySelector<HTMLButtonElement>('button[type=submit]')!;

  async function typeEmail(value: string) {
    const input = page.querySelector<HTMLInputElement>('#email')!;
    input.value = value;
    input.dispatchEvent(new Event('input'));
    await fixture.whenStable();
  }

  async function pickFile(type: string, name: string) {
    const input = page.querySelector<HTMLInputElement>('input[type=file]')!;
    Object.defineProperty(input, 'files', {
      value: [new File(['x'], name, { type })],
      configurable: true,
    });
    input.dispatchEvent(new Event('change'));
    await fixture.whenStable();
  }

  async function submit() {
    await typeEmail('ana@example.com');
    await pickFile('image/png', 'id.png');
    button().click();
    await fixture.whenStable();
    return http.expectOne('/api/onboardings');
  }

  it('enables the button only with a valid email and an image', async () => {
    expect(button().disabled).toBe(true);
    await typeEmail('not-an-email');
    await pickFile('image/png', 'id.png');
    expect(button().disabled).toBe(true);

    await typeEmail('ana@example.com');
    expect(button().disabled).toBe(false);
  });

  it('rejects an unsupported file without calling the API', async () => {
    await pickFile('application/pdf', 'id.pdf');

    expect(page.textContent).toContain('Unsupported file');
    http.expectNone('/api/onboardings');
  });

  it('sends the form data and shows the extracted data', async () => {
    const request = await submit();
    const body = request.request.body as FormData;
    expect(body.get('email')).toBe('ana@example.com');
    expect((body.get('document') as File).name).toBe('id.png');
    expect(page.textContent).toContain('Processing...');

    request.flush({
      requestId: 1,
      email: 'ana@example.com',
      fullName: 'Ana Torres',
      documentNumber: '70154892',
      documentType: 'DNI',
      createdAt: '2026-01-01T10:00:00Z',
    });
    await fixture.whenStable();

    expect(page.textContent).toContain('Ana Torres');
    expect(page.textContent).toContain('70154892');
    expect(page.textContent).not.toContain('OCR confidence');
  });

  it('asks for another image when the document cannot be read', async () => {
    (await submit()).flush({}, { status: 422, statusText: 'Unprocessable' });
    await fixture.whenStable();

    expect(page.textContent).toContain('We could not read your document');
    expect(page.textContent).toContain('Choose another image');
    expect(button().disabled).toBe(true);
  });

  it('keeps the image for a retry when the service fails', async () => {
    (await submit()).flush({}, { status: 503, statusText: 'Unavailable' });
    await fixture.whenStable();

    expect(page.textContent).toContain('Service unavailable');
    expect(button().disabled).toBe(false);
  });
});
