$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName System.Windows.Forms
Add-Type -AssemblyName System.Drawing
[System.Threading.Thread]::CurrentThread.CurrentUICulture = 'pt-BR'
$assembly = [Reflection.Assembly]::LoadFrom('C:/Users/Theo/Desktop/Mint/build_tmp/usb_atual/bin/Licorne.exe')
$type = $assembly.GetType('Project_Mint.ChoixActionModule', $true)
$form = [Activator]::CreateInstance($type, [object[]]@($null, $null))
try {
  $form.ShowInTaskbar = $false
  $form.StartPosition = 'Manual'
  $form.Location = New-Object System.Drawing.Point(-30000,-30000)
  $form.Show()
  [System.Windows.Forms.Application]::DoEvents()
  foreach ($width in @(1334, 900, 600)) {
    $form.ClientSize = New-Object System.Drawing.Size($width, 750)
    $type.GetMethod('ArrangeModuleActions', [Reflection.BindingFlags]'NonPublic,Instance').Invoke($form, @()) | Out-Null
    $panel = $form.Controls['connectionPanel']
    $mode = $panel.Controls['connectionMode']
    if ($null -eq $panel -or $panel.Top -lt 0 -or $panel.Bottom -gt 750 -or $mode.Items[1] -ne 'USB') { throw 'Painel USB fora da tela ou ausente' }
    Write-Output ('PASS largura=' + $width + ' painel=' + $panel.Bounds + ' modos=' + ($mode.Items -join ','))
    if ($width -eq 1334) {
      $bitmap = New-Object System.Drawing.Bitmap($form.Width, $form.Height)
      $form.DrawToBitmap($bitmap, (New-Object System.Drawing.Rectangle(0,0,$form.Width,$form.Height)))
      $bitmap.Save('C:/Users/Theo/Desktop/Mint/build_tmp/usb_atual/painel.png')
      $bitmap.Dispose()
    }
  }
} finally { $form.Dispose() }
