# download-sample-faces.ps1
# Downloads two sample images into FaceServer\faces\1 and FaceServer\faces\2 for quick testing.

$solutionRoot = Split-Path -Parent $MyInvocation.MyCommand.Definition
$facesRoot = Join-Path $solutionRoot 'faces'

$users = @{
    1 = 'https://raw.githubusercontent.com/opencv/opencv/master/samples/data/lena.jpg'
    2 = 'https://raw.githubusercontent.com/opencv/opencv/master/samples/data/face.jpg'
}

foreach ($id in $users.Keys) {
    $dir = Join-Path $facesRoot ([string]$id)
    if (-Not (Test-Path $dir)) { New-Item -ItemType Directory -Path $dir | Out-Null }
    $url = $users[$id]
    $dest = Join-Path $dir ("sample_$id.jpg")
    try {
        Write-Host "Downloading $url -> $dest"
        Invoke-WebRequest -Uri $url -OutFile $dest -UseBasicParsing -ErrorAction Stop
        Write-Host "Downloaded for user $id"
    }
    catch {
        Write-Warning "Failed to download $url : $_"
    }
}

Write-Host "Done. Put more sample face images into subfolders faces\\<UserId> to improve training."