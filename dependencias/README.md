# Dependências para instalação offline

## .NET Framework 4.8 (somente Windows 7 SP1 e 8.1)

| Item | Valor |
|---|---|
| Arquivo | `NDP48-x86-x64-AllOS-ENU.exe` (≈ 116 MB, instalador offline, 32 e 64 bits) |
| Origem | Microsoft (download.microsoft.com), [KB4503548](https://support.microsoft.com/help/4503548) |
| Assinatura | Microsoft Corporation, verificada como válida em 04/12/2026 |
| SHA-256 | `0A3A390C47E639D0F7FC65B21195FEE6B7F65B066F80F70C60FAB191D14B7E40` |

### Quando instalar

- **Windows 10 (versão 1903 ou mais nova) e Windows 11:** **não precisa**, o .NET 4.8 já vem no sistema.
- **Windows 7 SP1 / 8.1:** instalar uma vez, se a calculadora não abrir.

### Como saber se já está instalado

Abra o PowerShell e rode:

```powershell
(Get-ItemProperty 'HKLM:\SOFTWARE\Microsoft\NET Framework Setup\NDP\v4\Full').Release
```

Resultado **528040 ou maior** = .NET 4.8 instalado.

### Como instalar

1. Copie `NDP48-x86-x64-AllOS-ENU.exe` para o computador.
2. Dê dois cliques e siga as telas (precisa de permissão de administrador).
3. Reinicie o computador se for pedido.

> No Windows 7, o sistema precisa estar no **Service Pack 1** e, de preferência, com as atualizações do Windows Update em dia. Elas trazem os certificados necessários para a rota automática do Google.

### Conferir a integridade do arquivo

```powershell
Get-FileHash .\NDP48-x86-x64-AllOS-ENU.exe -Algorithm SHA256
Get-AuthenticodeSignature .\NDP48-x86-x64-AllOS-ENU.exe
```

O hash deve bater com o da tabela e a assinatura deve aparecer como `Valid`, emitida para Microsoft Corporation.

> O instalador **não** vai para o repositório Git (é grande e pode ser baixado de novo). Ele fica só nesta pasta local e no pacote de distribuição.
