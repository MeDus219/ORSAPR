namespace Wrapper
{
    using System;
    using System.Runtime.InteropServices;
    using System.Threading;
    using Kompas6API5;
    using Kompas6Constants3D;

    /// <summary>
    /// Класс-обёртка над COM API 5 системы автоматизированного проектирования КОМПАС-3D,
    /// инкапсулирующий операции запуска САПР, создания документов, эскизов и 3D-построений.
    /// </summary>
    public class KompasWrapper
    {
        private KompasObject _kompasObject;
        private ksDocument3D _document3D;
        private ksPart _part;

        /// <summary>
        /// Запускает процесс КОМПАС-3D или подключается к уже запущенному экземпляру
        /// и ожидает полной инициализации COM API.
        /// </summary>
        public void OpenCAD()
        {
            if (_kompasObject != null)
            {
                try
                {
                    _kompasObject.Visible = true;
                    _kompasObject.ActivateControllerAPI();
                    return;
                }
                catch (COMException)
                {
                    _kompasObject = null;
                }
            }

            try
            {
                _kompasObject = (KompasObject)Marshal.GetActiveObject("KOMPAS.Application.5");
            }
            catch (COMException)
            {
                Type kompasType = Type.GetTypeFromProgID("KOMPAS.Application.5");
                if (kompasType == null)
                {
                    throw new InvalidOperationException(
                        "Не найден установленный КОМПАС-3D (KOMPAS.Application.5).");
                }

                _kompasObject = (KompasObject)Activator.CreateInstance(kompasType);
            }

            WaitUntilKompasReady();
        }

        /// <summary>
        /// Создаёт новый пустой документ трёхмерной детали и получает интерфейс
        /// её верхней (основной) сборочной единицы.
        /// </summary>
        public void CreateDocument3D()
        {
            _document3D = (ksDocument3D)_kompasObject.Document3D();
            _document3D.Create(false, true);
            _part = (ksPart)_document3D.GetPart((short)Part_Type.pTop_Part);
        }

        /// <summary>
        /// Создаёт новый двумерный эскиз на указанной базовой координатной плоскости.
        /// </summary>
        /// <param name="planeType">Идентификатор базовой плоскости из перечисления <see cref="Obj3dType"/>.</param>
        /// <returns>Сущность созданного эскиза.</returns>
        public ksEntity CreateSketch(short planeType)
        {
            ksEntity plane = (ksEntity)_part.GetDefaultEntity(planeType);
            ksEntity sketchEntity = (ksEntity)_part.NewEntity((short)Obj3dType.o3d_sketch);
            ksSketchDefinition sketchDef = (ksSketchDefinition)sketchEntity.GetDefinition();
            sketchDef.SetPlane(plane);
            sketchEntity.Create();
            return sketchEntity;
        }

        /// <summary>
        /// Создаёт вспомогательную смещённую плоскость параллельно базовой
        /// и размещает на ней новый двумерный эскиз.
        /// </summary>
        /// <param name="basePlaneType">Идентификатор базовой плоскости из перечисления <see cref="Obj3dType"/>.</param>
        /// <param name="offset">Величина смещения вспомогательной плоскости, мм.</param>
        /// <returns>Сущность созданного на смещённой плоскости эскиза.</returns>
        public ksEntity CreateOffsetSketch(short basePlaneType, double offset)
        {
            ksEntity basePlane = (ksEntity)_part.GetDefaultEntity(basePlaneType);
            ksEntity offsetPlane = (ksEntity)_part.NewEntity(
                (short)Obj3dType.o3d_planeOffset);
            ksPlaneOffsetDefinition offsetDef =
                (ksPlaneOffsetDefinition)offsetPlane.GetDefinition();
            offsetDef.SetPlane(basePlane);
            offsetDef.direction = true;
            offsetDef.offset = offset;
            offsetPlane.Create();

            ksEntity sketchEntity = (ksEntity)_part.NewEntity((short)Obj3dType.o3d_sketch);
            ksSketchDefinition sketchDef = (ksSketchDefinition)sketchEntity.GetDefinition();
            sketchDef.SetPlane(offsetPlane);
            sketchEntity.Create();
            return sketchEntity;
        }

        /// <summary>
        /// Отрисовывает замкнутый прямоугольный контур из четырёх отрезков
        /// в плоскости редактируемого 2D-эскиза.
        /// </summary>
        /// <param name="sketch">Интерфейс редактирования 2D-документа эскиза.</param>
        /// <param name="x1">Координата X левого нижнего угла прямоугольника, мм.</param>
        /// <param name="y1">Координата Y левого нижнего угла прямоугольника, мм.</param>
        /// <param name="x2">Координата X правого верхнего угла прямоугольника, мм.</param>
        /// <param name="y2">Координата Y правого верхнего угла прямоугольника, мм.</param>
        public void CreateRectangle(
            ksDocument2D sketch,
            double x1,
            double y1,
            double x2,
            double y2)
        {
            sketch.ksLineSeg(x1, y1, x2, y1, 1);
            sketch.ksLineSeg(x2, y1, x2, y2, 1);
            sketch.ksLineSeg(x2, y2, x1, y2, 1);
            sketch.ksLineSeg(x1, y2, x1, y1, 1);
        }

        /// <summary>
        /// Отрисовывает окружность заданного радиуса в плоскости редактируемого 2D-эскиза.
        /// </summary>
        /// <param name="sketch">Интерфейс редактирования 2D-документа эскиза.</param>
        /// <param name="xc">Координата X центра окружности, мм.</param>
        /// <param name="yc">Координата Y центра окружности, мм.</param>
        /// <param name="rad">Радиус окружности, мм.</param>
        public void CreateCircle(ksDocument2D sketch, double xc, double yc, double rad)
        {
            sketch.ksCircle(xc, yc, rad, 1);
        }

        /// <summary>
        /// Выполняет твердотельное выдавливание эскиза в прямом направлении на заданную длину.
        /// </summary>
        /// <param name="sketchEntity">Сущность замкнутого эскиза.</param>
        /// <param name="length">Глубина выдавливания, мм.</param>
        public void ExtrudeFace(ksEntity sketchEntity, double length)
        {
            ksEntity extrusion = (ksEntity)_part.NewEntity(
                (short)Obj3dType.o3d_bossExtrusion);
            ksBossExtrusionDefinition extrusionDef =
                (ksBossExtrusionDefinition)extrusion.GetDefinition();
            extrusionDef.SetSketch(sketchEntity);
            extrusionDef.directionType = (short)Direction_Type.dtNormal;
            extrusionDef.SetSideParam(true, (short)End_Type.etBlind, length, 0, false);
            extrusion.Create();
        }

        /// <summary>
        /// Выполняет двустороннее вырезание выдавливанием через переднюю стенку корпуса
        /// для формирования сквозных отверстий под динамики.
        /// </summary>
        /// <param name="sketchEntity">Сущность эскиза с контурами вырезов.</param>
        /// <param name="length">Глубина выреза в каждую сторону от плоскости эскиза, мм.</param>
        public void CutExtrudeFace(ksEntity sketchEntity, double length)
        {
            ksEntity cut = (ksEntity)_part.NewEntity((short)Obj3dType.o3d_cutExtrusion);
            ksCutExtrusionDefinition cutDef = (ksCutExtrusionDefinition)cut.GetDefinition();
            cutDef.SetSketch(sketchEntity);
            cutDef.directionType = (short)Direction_Type.dtBoth;
            cutDef.SetSideParam(true, (short)End_Type.etBlind, length, 0, false);
            cutDef.SetSideParam(false, (short)End_Type.etBlind, length, 0, false);
            cut.Create();
        }

        /// <summary>
        /// Выполняет одностороннее вырезание выдавливанием в обратном направлении
        /// для формирования замкнутой внутренней полости корпуса.
        /// </summary>
        /// <param name="sketchEntity">Сущность эскиза внутреннего контура на смещённой плоскости.</param>
        /// <param name="length">Глубина выреза внутренней полости, мм.</param>
        public void CutExtrudeNormal(ksEntity sketchEntity, double length)
        {
            ksEntity cut = (ksEntity)_part.NewEntity((short)Obj3dType.o3d_cutExtrusion);
            ksCutExtrusionDefinition cutDef = (ksCutExtrusionDefinition)cut.GetDefinition();
            cutDef.SetSketch(sketchEntity);
            cutDef.directionType = (short)Direction_Type.dtReverse;
            cutDef.SetSideParam(false, (short)End_Type.etBlind, length, 0, false);
            cut.Create();
        }

        /// <summary>
        /// Ожидает завершения инициализации процесса КОМПАС-3D и активации контроллера API
        /// при холодном запуске приложения.
        /// </summary>
        private void WaitUntilKompasReady()
        {
            const int maxAttempts = 60;
            const int delayMs = 500;

            for (int attempt = 0; attempt < maxAttempts; attempt++)
            {
                try
                {
                    _kompasObject.Visible = true;
                    _kompasObject.ActivateControllerAPI();
                    return;
                }
                catch (COMException)
                {
                    Thread.Sleep(delayMs);
                }
            }

            throw new TimeoutException(
                "КОМПАС-3D не успел инициализировать API за отведённое время.");
        }
    }
}