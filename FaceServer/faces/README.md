This folder holds sample face images used for training the FaceServer.

Structure expected by the server:
- faces\<UserId>\*.jpg (or .png)

Example:
- faces\1\img1.jpg
- faces\1\img2.jpg

Minimum: put at least 1 image per user; more images give better results.

You can manually copy your own images into `faces\<UserId>`.

Or run `download-sample-faces.ps1` (PowerShell) to fetch two public example images into `faces\1` and `faces\2` for quick testing.

After placing images, open the Face Server UI and click "Train Faces" to build the model.
