// See https://aka.ms/new-console-template for more information

using modelfactory.classes;
using modelfactory.classes.models.persist;
using modelfactory.classes.models.temp;
//---------------------------------------------
Console.WriteLine("Hello, World!");

matrikkelAdresse eksempel = new()
{
    adresseTekst = "Carl Kjelsens vei 25",
    east = 10.745631,
    EPSG = 4258,
    lokalId = 285679914,
    north = 59.961104
};

CsvScanner.FindMatchingRows(@"res/matrikkelen_adresse_top200.csv",eksempel);
//---------------------------------------------
ModelStorage<matrikkelAdresse> matrikkelModeler = new();
ModelStorage<Eiendom> eiendomsModeler = new();

CsvScanner.MakeModels<matrikkelAdresse>(@"res/matrikkelen_adresse_top200.csv",';');
matrikkelModeler.StorageList.AddRange(CsvScanner.MakeModels<matrikkelAdresse>(@"res/matrikkelen_adresse_top200.csv",';'));
eiendomsModeler.StorageList.AddRange(CsvScanner.MakeModels<Eiendom>(@"res/førsteEnergimerkingCSVtop200.csv",','));

Console.WriteLine($"Adressen til første energiattest: {eiendomsModeler.StorageList[0].GateAdresse}");
//---------------------------------------------