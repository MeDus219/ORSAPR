namespace Wrapper
{
    using System;
    using System.Runtime.InteropServices;
    using System.Threading;
    using Kompas6API5;
    using Kompas6Constants3D;

    /// <summary>
    /// Класс-обёртка над COM API 5 системы КОМПАС-3D, инкапсулирующий
    /// операции запуска САПР, создания документов, эскизов и 3D-построений.
    /// </summary>
    public class KompasWrapper
    {
        //TODO: XML-comments
        private KompasObject _kompasObject;
        private ksDocument3D _document3D;
        private ksPart _part;

        /// <summary>
        /// Запускает процесс КОМПАС-3D или подключается к запущенному
        /// экземпляру и ожидает инициализации COM API.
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
                _kompasObject = (KompasObject)Marshal.GetActiveObject(
                    "KOMPAS.Application.5");
            }
            catch (COMException)
            {
                Type kompasType = Type.GetTypeFromProgID(
                    "KOMPAS.Application.5");
                if (kompasType == null)
                {
                    throw new InvalidOperationException(
                        "Не найден установленный КОМПАС-3D "
                        + "(KOMPAS.Application.5).");
                }

                _kompasObject =
                    (KompasObject)Activator.CreateInstance(kompasType);
            }

            WaitUntilKompasReady();
        }

        /// <summary>
        /// Создаёт новый пустой документ трёхмерной детали и получает
        /// интерфейс её основной сборочной единицы.
        /// </summary>
        public void CreateDocument3D()
        {
            _document3D = (ksDocument3D)_kompasObject.Document3D();
            _document3D.Create(false, true);
            _part = (ksPart)_document3D.GetPart(
                (short)Part_Type.pTop_Part);
        }

        /// <summary>
        /// Создаёт новый двумерный эскиз на указанной базовой плоскости.
        /// </summary>
        /// <param name="planeType">
        /// Идентификатор плоскости из <see cref="Obj3dType"/>.
        /// </param>
        /// <returns>Сущность созданного эскиза.</returns>
        public ksEntity CreateSketch(short planeType)
        {
            ksEntity plane = (ksEntity)_part.GetDefaultEntity(planeType);
            ksEntity sketchEntity =
                (ksEntity)_part.NewEntity((short)Obj3dType.o3d_sketch);
            ksSketchDefinition sketchDef =
                (ksSketchDefinition)sketchEntity.GetDefinition();
            sketchDef.SetPlane(plane);
            sketchEntity.Create();
            return sketchEntity;
        }

        /// <summary>
        /// Создаёт вспомогательную смещённую плоскость параллельно
        /// базовой и размещает на ней новый двумерный эскиз.
        /// </summary>
        /// <param name="basePlaneType">
        /// Идентификатор плоскости из <see cref="Obj3dType"/>.
        /// </param>
        /// <param name="offset">Смещение плоскости, мм.</param>
        /// <returns>Сущность созданного на плоскости эскиза.</returns>
        public ksEntity CreateOffsetSketch(short basePlaneType, double offset)
        {
            ksEntity basePlane = (ksEntity)_part.GetDefaultEntity(
                basePlaneType);
            ksEntity offsetPlane = (ksEntity)_part.NewEntity(
                (short)Obj3dType.o3d_planeOffset);
            ksPlaneOffsetDefinition offsetDef =
                (ksPlaneOffsetDefinition)offsetPlane.GetDefinition();
            offsetDef.SetPlane(basePlane);
            offsetDef.direction = true;
            offsetDef.offset = offset;
            offsetPlane.Create();

            ksEntity sketchEntity =
                (ksEntity)_part.NewEntity((short)Obj3dType.o3d_sketch);
            ksSketchDefinition sketchDef =
                (ksSketchDefinition)sketchEntity.GetDefinition();
            sketchDef.SetPlane(offsetPlane);
            sketchEntity.Create();
            return sketchEntity;
        }

        /// <summary>
        /// Отрисовывает замкнутый прямоугольный контур из четырёх
        /// отрезков в плоскости редактируемого 2D-эскиза.
        /// </summary>
        /// <param name="sketch">Интерфейс редактирования эскиза.</param>
        /// <param name="x1">Координата X левого нижнего угла, мм.</param>
        /// <param name="y1">Координата Y левого нижнего угла, мм.</param>
        /// <param name="x2">Координата X правого верхнего угла, мм.</param>
        /// <param name="y2">Координата Y правого верхнего угла, мм.</param>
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
        /// Отрисовывает окружность заданного радиуса в 2D-эскизе.
        /// </summary>
        /// <param name="sketch">Интерфейс редактирования эскиза.</param>
        /// <param name="xc">Координата X центра окружности, мм.</param>
        /// <param name="yc">Координата Y центра окружности, мм.</param>
        /// <param name="rad">Радиус окружности, мм.</param>
        public void CreateCircle(
            ksDocument2D sketch,
            double xc,
            double yc,
            double rad)
        {
            sketch.ksCircle(xc, yc, rad, 1);
        }

        /// <summary>
        /// Выполняет твердотельное выдавливание эскиза в прямом
        /// направлении на заданную длину.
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
            extrusionDef.SetSideParam(
                true,
                (short)End_Type.etBlind,
                length,
                0,
                false);
            extrusion.Create();
        }

        /// <summary>
        /// Выполняет твердотельное выдавливание эскиза в обратном
        /// направлении на заданную длину.
        /// </summary>
        /// <param name="sketchEntity">Сущность замкнутого эскиза.</param>
        /// <param name="length">Глубина выдавливания, мм.</param>
        public void ExtrudeReverse(ksEntity sketchEntity, double length)
        {
            ksEntity extrusion = (ksEntity)_part.NewEntity(
                (short)Obj3dType.o3d_bossExtrusion);
            ksBossExtrusionDefinition extrusionDef =
                (ksBossExtrusionDefinition)extrusion.GetDefinition();
            extrusionDef.SetSketch(sketchEntity);
            extrusionDef.directionType = (short)Direction_Type.dtReverse;
            extrusionDef.SetSideParam(
                false,
                (short)End_Type.etBlind,
                length,
                0,
                false);
            extrusion.Create();
        }

        /// <summary>
        /// Выполняет двустороннее вырезание выдавливанием через
        /// переднюю стенку корпуса для отверстий под динамики.
        /// </summary>
        /// <param name="sketchEntity">Сущность эскиза вырезов.</param>
        /// <param name="length">Глубина выреза в обе стороны, мм.</param>
        public void CutExtrudeFace(ksEntity sketchEntity, double length)
        {
            ksEntity cut = (ksEntity)_part.NewEntity(
                (short)Obj3dType.o3d_cutExtrusion);
            ksCutExtrusionDefinition cutDef =
                (ksCutExtrusionDefinition)cut.GetDefinition();
            cutDef.SetSketch(sketchEntity);
            cutDef.directionType = (short)Direction_Type.dtBoth;
            cutDef.SetSideParam(
                true,
                (short)End_Type.etBlind,
                length,
                0,
                false);
            cutDef.SetSideParam(
                false,
                (short)End_Type.etBlind,
                length,
                0,
                false);
            cut.Create();
        }

        /// <summary>
        /// Выполняет одностороннее вырезание выдавливанием в обратном
        /// направлении для формирования замкнутой внутренней полости.
        /// </summary>
        /// <param name="sketchEntity">Сущность внутреннего эскиза.</param>
        /// <param name="length">Глубина выреза полости, мм.</param>
        public void CutExtrudeNormal(ksEntity sketchEntity, double length)
        {
            ksEntity cut = (ksEntity)_part.NewEntity(
                (short)Obj3dType.o3d_cutExtrusion);
            ksCutExtrusionDefinition cutDef =
                (ksCutExtrusionDefinition)cut.GetDefinition();
            cutDef.SetSketch(sketchEntity);
            cutDef.directionType = (short)Direction_Type.dtReverse;
            cutDef.SetSideParam(
                false,
                (short)End_Type.etBlind,
                length,
                0,
                false);
            cut.Create();
        }

        /// <summary>
        /// Выполняет скругление всех внешних рёбер основного корпуса
        /// заданным радиусом.
        /// </summary>
        /// <param name="radius">Радиус скругления рёбер, мм.</param>
        public void FilletExternalEdges(double radius)
        {
            ksEntity fillet =
                (ksEntity)_part.NewEntity((short)Obj3dType.o3d_fillet);
            ksFilletDefinition filletDef =
                (ksFilletDefinition)fillet.GetDefinition();
            filletDef.radius = radius;
            filletDef.tangent = false;

            ksEntityCollection edges =
                (ksEntityCollection)_part.EntityCollection(
                    (short)Obj3dType.o3d_edge);
            ksEntityCollection selectedEdges =
                (ksEntityCollection)filletDef.array();

            for (int i = 0; i < edges.GetCount(); i++)
            {
                selectedEdges.Add(edges.GetByIndex(i));
            }

            fillet.Create();
        }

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
                "КОМПАС-3D не успел инициализировать API "
                + "за отведённое время.");
        }

        /// <summary>
        /// Закрывает активный 3D-документ в КОМПАС-3D без сохранения.
        /// </summary>
        public void CloseDocument()
        {
            if (_document3D != null)
            {
                _document3D.close();
                _document3D = null;
            }
        }
    }
}