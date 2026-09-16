// Stien til din Unity heightmap-mappe
var inputFolder = new Folder("C:/Users/niels/Desktop/UnitySpil/PI3DV_Mini-Project/Assets/Data/Heightmaps");

if (inputFolder.exists) {
    var fileList = inputFolder.getFiles(/\.(png|jpg|jpeg|tif|tiff)$/i);
    var outputFolder = new Folder(inputFolder + "/Converted_Raw");
    if (!outputFolder.exists) outputFolder.create();
    
    var rawSaveOptions = new RawSaveOptions();

    for (var i = 0; i < fileList.length; i++) {
        var doc = open(fileList[i]);
        
        // Navngivning uden den gamle filtype
        var fileNameWithoutExtension = doc.name.substring(0, doc.name.lastIndexOf("."));
        var saveFile = new File(outputFolder + "/" + fileNameWithoutExtension + ".raw");
        
        // Gemmer som Photoshop Raw (.raw)
        doc.saveAs(saveFile, rawSaveOptions, true);
        
        // RETTELSE: Den officielle og korrekte konstant i Adobe Photoshop
        doc.close();
    }
    alert("Batch-konvertering fuldført! Filerne er gemt i mappen 'Converted_Raw'.");
} else {
    alert("Fejl: Mappen kunne ikke findes. Tjek om stien er stavet rigtigt.");
}
