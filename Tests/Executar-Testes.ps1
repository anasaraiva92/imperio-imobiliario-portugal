param(
    [string]$Relatorio = ""
)
$ErrorActionPreference = "Stop"
$Raiz = Split-Path -Parent $PSScriptRoot
$Baterias = [ordered]@{
    Vitoria = 25
    Prisao = 24
    Cartas = 25
    Libertacao = 38
    Bots = 41
    Construcoes = 26
    Persistencia = 25
    FalhaSimultanea = 1
    DividasBots = 16
    DividasComplementares = 12
    IntegracaoTurnos = 8
    EmprestimosJuros = 20
    FinanceirosPrincipais = 30
    FinanceirosComplementares = 16
}
$Publicos = @(
    "Data\Cartas\caixa.json"
    "Data\Cartas\sorte.json"
    "Data\Tabuleiros\portugal.json"
)
$Temporaria = Join-Path (
    [IO.Path]::GetTempPath()
) ("ImperioImobiliarioPortugal-Testes-" + [Guid]::NewGuid().ToString("N"))
if ([string]::IsNullOrWhiteSpace($Relatorio)) {
    $PastaRelatorios = Join-Path $PSScriptRoot "Execucoes"
    New-Item -ItemType Directory -Path $PastaRelatorios -Force |
        Out-Null
    $Relatorio = Join-Path $PastaRelatorios (
        "Testes-" + (Get-Date -Format "yyyyMMdd-HHmmss-fff") + ".txt"
    )
}
$Relatorio = [IO.Path]::GetFullPath($Relatorio)
$L = @(
    "===== IMPERIO IMOBILIARIO PORTUGAL ====="
    "REGRESSAO AUTOMATIZADA"
    "Data: $(Get-Date)"
    ""
)
$Aprovadas = 0
$Falhadas = 0
$Cenarios = 0
$Verificacoes = 0
$CodigoFinal = 1
$Cronometro = [Diagnostics.Stopwatch]::StartNew()
function CopiarPublico($Relativo) {
    $Origem = Join-Path $Raiz $Relativo
    $Destino = Join-Path $Temporaria $Relativo
    New-Item -ItemType Directory `
        -Path (Split-Path -Parent $Destino) `
        -Force | Out-Null
    Copy-Item -LiteralPath $Origem -Destination $Destino
    $H1 = (Get-FileHash -LiteralPath $Origem).Hash
    $H2 = (Get-FileHash -LiteralPath $Destino).Hash
    if ($H1 -ne $H2) {
        throw "Copia incorreta: $Relativo"
    }
}
function ExecutarProcesso($Executavel, $Argumentos, $Pasta, $Limite) {
    $Info = New-Object Diagnostics.ProcessStartInfo
    $Info.FileName = $Executavel
    $Info.Arguments = $Argumentos
    $Info.WorkingDirectory = $Pasta
    $Info.UseShellExecute = $false
    $Info.CreateNoWindow = $true
    $Info.RedirectStandardOutput = $true
    $Info.RedirectStandardError = $true
    $Processo = New-Object Diagnostics.Process
    $Processo.StartInfo = $Info
    try {
        if (-not $Processo.Start()) {
            throw "Nao foi possivel iniciar o processo."
        }
        $Handle = $Processo.Handle
        $Saida = $Processo.StandardOutput.ReadToEndAsync()
        $Erros = $Processo.StandardError.ReadToEndAsync()
        $Terminou = $Processo.WaitForExit($Limite)
        if (-not $Terminou) {
            if (-not $Processo.HasExited) {
                $Processo.Kill()
            }
            $Processo.WaitForExit()
            throw "Tempo limite de execucao ultrapassado."
        }
        $Processo.WaitForExit()
        return [PSCustomObject]@{
            Codigo = $Processo.ExitCode
            Saida = $Saida.GetAwaiter().GetResult()
            Erros = $Erros.GetAwaiter().GetResult()
        }
    }
    finally {
        $Processo.Dispose()
    }
}
try {
    $Dotnet = (Get-Command dotnet.exe -ErrorAction Stop).Source
    New-Item -ItemType Directory -Path $Temporaria |
        Out-Null
    $L += "===== AMBIENTE ISOLADO ====="
    $L += "Pasta: $Temporaria"
    CopiarPublico "MonopolioPortugalFuncional.csproj"
    CopiarPublico "Program.cs"
    CopiarPublico "Assets\logo_monopolio.png"
    foreach ($Pasta in @("Core", "Services", "UI")) {
        $Origem = Join-Path $Raiz $Pasta
        Get-ChildItem -LiteralPath $Origem -Filter "*.cs" -File -Recurse |
            ForEach-Object {
                $Relativo = $_.FullName.Substring($Raiz.Length + 1)
                CopiarPublico $Relativo
            }
    }
    foreach ($Recurso in $Publicos) {
        CopiarPublico $Recurso
    }
    foreach ($Nome in $Baterias.Keys) {
        $Pasta = Join-Path $PSScriptRoot $Nome
        $Projetos = @(
            Get-ChildItem -LiteralPath $Pasta -Filter "*.csproj" -File
        )
        if ($Projetos.Count -ne 1) {
            throw "Projeto de teste incorreto: $Nome"
        }
        CopiarPublico "Tests\$Nome\Program.cs"
        CopiarPublico (
            "Tests\$Nome\" + $Projetos[0].Name
        )
        foreach ($Recurso in $Publicos) {
            CopiarPublico "Tests\$Nome\$Recurso"
        }
    }
    $L += "Codigo e recursos publicos: COPIADOS"
    $L += "Dados pessoais: NAO COPIADOS"
    $Principal = Join-Path $Temporaria "MonopolioPortugalFuncional.csproj"
    $L += ""
    $L += "===== COMPILACAO PRINCIPAL ====="
    $Build = ExecutarProcesso `
        $Dotnet `
        ('build "' + $Principal + '" --configuration Debug --nologo') `
        $Temporaria `
        300000
    $L += $Build.Saida
    $L += $Build.Erros
    if ($Build.Codigo -ne 0) {
        throw "Falha na compilacao principal."
    }
    $DllPrincipal = Join-Path $Temporaria `
        "bin\Debug\net8.0-windows\MonopolioPortugalFuncional.dll"
    $HashPrincipal = (Get-FileHash -LiteralPath $DllPrincipal).Hash
    $L += "SHA256 DLL: $HashPrincipal"
    foreach ($Nome in $Baterias.Keys) {
        $L += ""
        $L += "===== BATERIA: $Nome ====="
        Write-Host "A executar: $Nome"
        try {
            $Pasta = Join-Path $Temporaria "Tests\$Nome"
            $Projeto = @(
                Get-ChildItem -LiteralPath $Pasta -Filter "*.csproj" -File
            )[0]
            $Build = ExecutarProcesso `
                $Dotnet `
                ('build "' + $Projeto.FullName + '" --configuration Debug --nologo') `
                $Pasta `
                300000
            $L += $Build.Saida
            $L += $Build.Erros
            if ($Build.Codigo -ne 0) {
                throw "Falha de compilacao."
            }
            $Bin = Join-Path $Pasta "bin\Debug\net8.0-windows"
            $Exe = Join-Path $Bin ($Projeto.BaseName + ".exe")
            $Dll = Join-Path $Bin "MonopolioPortugalFuncional.dll"
            if ((Get-FileHash -LiteralPath $Dll).Hash -ne $HashPrincipal) {
                throw "DLL principal diferente."
            }
            foreach ($Recurso in $Publicos) {
                $Original = Join-Path $Temporaria $Recurso
                $Compilado = Join-Path $Bin $Recurso
                if (
                    (Get-FileHash -LiteralPath $Original).Hash -ne
                    (Get-FileHash -LiteralPath $Compilado).Hash
                ) {
                    throw "Recurso incorreto: $Recurso"
                }
            }
            $Resultado = ExecutarProcesso $Exe "" $Bin 120000
            $L += $Resultado.Saida
            $L += $Resultado.Erros
            $Pass = [regex]::Matches(
                $Resultado.Saida,
                '(?im)^\s*PASS\s*:'
            ).Count
            $Fail = [regex]::Matches(
                $Resultado.Saida,
                '(?im)^\s*FAIL\s*:'
            ).Count
            $Esperado = [int]$Baterias[$Nome]
            if ($Nome -eq "FalhaSimultanea") {
                $Esperado = 14
            }
            $L += "Codigo de saida: $($Resultado.Codigo)"
            $L += "PASS: $Pass"
            $L += "FAIL: $Fail"
            $L += "Verificacoes esperadas: $Esperado"
            if (
                $Resultado.Codigo -ne 0 -or
                $Fail -ne 0 -or
                $Pass -ne $Esperado -or
                -not [string]::IsNullOrWhiteSpace($Resultado.Erros)
            ) {
                throw "Resultado da bateria incorreto."
            }
            $Aprovadas++
            $Cenarios += [int]$Baterias[$Nome]
            $Verificacoes += $Pass
            $L += "BATERIA APROVADA."
            Write-Host "$Nome : APROVADA"
        }
        catch {
            $Falhadas++
            $L += "ERRO: $($_.Exception.Message)"
            $L += "BATERIA A ANALISAR."
            Write-Host "$Nome : A ANALISAR"
        }
    }
    if (
        $Aprovadas -eq 14 -and
        $Falhadas -eq 0 -and
        $Cenarios -eq 307 -and
        $Verificacoes -eq 320
    ) {
        $CodigoFinal = 0
    }
}
catch {
    $L += ""
    $L += "===== ERRO GERAL ====="
    $L += $_.Exception.Message
}
finally {
    $Cronometro.Stop()
    $L += ""
    $L += "===== RESUMO FINAL ====="
    $L += "Baterias aprovadas: $Aprovadas/14"
    $L += "Baterias falhadas: $Falhadas"
    $L += "Cenarios aprovados: $Cenarios/307"
    $L += "Verificacoes aprovadas: $Verificacoes/320"
    $L += "Duracao em segundos: $($Cronometro.Elapsed.TotalSeconds)"
    if ($CodigoFinal -eq 0) {
        try {
            if (Test-Path -LiteralPath $Temporaria) {
                Remove-Item -LiteralPath $Temporaria -Recurse -Force
            }
            $L += "Ambiente temporario: REMOVIDO"
            $L += "REGRESSAO PORTAVEL APROVADA."
        }
        catch {
            $CodigoFinal = 1
            $L += "Falha na limpeza do ambiente temporario."
            $L += "Pasta: $Temporaria"
        }
    }
    else {
        $L += "REGRESSAO PORTAVEL A ANALISAR."
        $L += "Ambiente preservado para diagnostico: $Temporaria"
    }
    $L += "Codigo de saida final: $CodigoFinal"
    $L | Set-Content -LiteralPath $Relatorio -Encoding UTF8
    $L | ForEach-Object { Write-Host $_ }
}
exit $CodigoFinal