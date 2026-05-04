import { test, expect } from '@playwright/test';

test('Dashboard deve carregar', async ({ page }) => {
  await page.goto('http://localhost:5173');

  await expect(page.locator('text=Bem-vindo!')).toBeVisible();
  await expect(page.locator('text=Saldo Atual')).toBeVisible();
});

test('Dashboard deve exibir erro após carregamento completo', async ({ page }) => {
  await page.goto('http://localhost:5173');

  await expect(page.locator('text=Bem-vindo!')).toBeVisible();

  await expect(
    page.getByText('Ocorreu um erro ao carregar os dados: Network Error')
  ).toBeVisible({ timeout: 15000 });

  await page.screenshot({ path: 'evidencias/dashboardError.png' });
});

test('Não é possivel cadastrar categoria e deve mostrar erro', async ({ page }) => {
  await page.goto('http://localhost:5173/categorias');

  await expect(page.getByText('Carregando...')).not.toBeVisible({ timeout: 15000 });

  await page.getByRole('button', { name: 'Adicionar Categoria' }).click();

  await page.getByLabel('Descrição').fill('Mercado Teste');

  await page.getByRole('button', { name: 'Salvar' }).click();

  await expect(
    page.getByText('Erro ao salvar categoria. Tente novamente.')
  ).toBeVisible();
});

test('Não é possivel cadastrar pessoa e deve mostrar erro', async ({ page }) => {
  await page.goto('http://localhost:5173/pessoas');

  await expect(page.getByText('Carregando...')).not.toBeVisible({ timeout: 15000 });

  await page.getByRole('button', { name: 'Adicionar Pessoa' }).click();

  await page.getByLabel('Nome').fill('RUAN TEST');
  await page.getByLabel('Data de Nascimento').fill('2000-10-26');

  await page.getByRole('button', { name: 'Salvar' }).click();

  await expect(
    page.getByText('Erro ao salvar pessoa. Tente novamente.')
  ).toBeVisible();
});