function Formulas(txtFormula, btnVariables, variables) {
	this.TxtFormula = '#' + txtFormula;
	this.BtnVariables = '#' + btnVariables;
	this.Variables = variables;

	var Buffer = [];
	var Operadores = [{ operador: '+', ascii: 43 }, { operador: '-', ascii: 45 }, { operador: '/', ascii: 47 }, { operador: '*', ascii: 42 }, { operador: '%', ascii: 37 }];
	var Decimal = { operador: '.', ascii: 46 };
	var Agrupacion = [{ operador: '(', ascii: 40 }, { operador: ')', ascii: 41 }];

	for (item of this.Variables) {
		$(this.BtnVariables).append('<button type="button" class="btn btn-sm btn-primary addVariable" data-variable = "' + item.Variable + '" data-impreso="{' + item.Variable + '}" data-monto=' + item.Monto + '>' + item.Variable + '</button> ');
	}

	$(this.BtnVariables).append('<button id="BorrarItem" type="button" class="btn btn-sm btn-danger"><i class="fa fa-arrow-left"></i></button> ');
	$(this.BtnVariables + " #BorrarItem").click(function () {
		if (Buffer.length > 0) {
			Buffer.pop();
		}
		$("#" + txtFormula).val(ImprimirBuffer(Buffer));
		$("#" + txtFormula).focus();
	});

	$(this.BtnVariables + " .addVariable").click(function () {
		var texto = "";
		if (Buffer.length == 0) {
			Buffer.push({ impreso: $(this).attr("data-impreso"), variable: $(this).attr("data-variable"), tipo: 1, valor: $(this).attr("data-monto") });
		} else {
			if (variables.some(i => i.Variable == Buffer[Buffer.length - 1].variable)) {
				return false;
			} else {
				Buffer.push({ impreso: $(this).attr("data-impreso"), variable: $(this).attr("data-variable"), tipo: 1, valor: $(this).attr("data-monto") });
			}
		}


		$("#" + txtFormula).val(ImprimirBuffer(Buffer));
		$("#" + txtFormula).focus();
	});

	$(this.TxtFormula).keypress(function (e) {
		if (Operadores.some(i => i.ascii == e.charCode) || Agrupacion.some(i => i.ascii == e.charCode)) {
			if (Buffer.length > 0) {
				if (Operadores.some(i => i.operador == e.key) && Operadores.some(i => i.operador == Buffer[Buffer.length - 1].variable)) {
					Buffer[Buffer.length - 1].impreso = e.key;
					Buffer[Buffer.length - 1].variable = e.key;
					$("#" + txtFormula).val(ImprimirBuffer(Buffer));
					return false;
				} else {
					Buffer.push({ impreso: e.key, variable: e.key, tipo: 1, valor: e.key });
				}
			} else {
				if (e.key == ')' || Operadores.some(i => i.operador == e.key)) {
					return false;
				} else {
					Buffer.push({ impreso: e.key, variable: e.key, tipo: 1, valor: e.key });
				}
			}
		}
		else {
			if ((typeof parseInt(e.key) == "number" && !Number.isNaN(parseInt(e.key))) || e.key == Decimal.operador) {
				if (Buffer.length > 0) {
					if (Buffer[Buffer.length - 1].impreso == "" || (Operadores.some(i => i.operador == Buffer[Buffer.length - 1].impreso) || Agrupacion.some(i => i.operador == Buffer[Buffer.length - 1].impreso))) {
						Buffer.push({ impreso: (e.key == Decimal.operador ? '0.' : e.key), variable: (e.key == Decimal.operador ? '0.' : e.key), tipo: 0, valor: (e.key == Decimal.operador ? '0.' : e.key) });
						$("#" + txtFormula).val(ImprimirBuffer(Buffer));
					} else {
						Buffer[Buffer.length - 1].impreso += e.key;
						Buffer[Buffer.length - 1].variable += e.key;
						Buffer[Buffer.length - 1].valor += e.key;
					}
				} else {
					Buffer.push({ impreso: e.key, variable: e.key, tipo: 0 });
				}
			}
			else {
				return false;
			}
		}

		$("#" + txtFormula).val(ImprimirBuffer(Buffer));
		return false;
	});


	$(this.TxtFormula).keydown(function (e) {
		if (e.keyCode == 8) return false;
		if (e.keyCode == 46) return false;
	});

	this.GetFormula = function () {
		return Buffer;
	}

	this.GetFormulaTraducida = function () {
		return Buffer.map(i => i.valor).join("");
	}

	this.FillBuffer = function () {
		if ($(this.TxtFormula).val() == "") {
			return false;
		} else {
			var buffer = $(this.TxtFormula).val().split(/(?=[-+*/()])|(?<=[-+*/()])/g);
			for (item of buffer) {
				Buffer.push({ impreso: item, variable: item, tipo: (typeof parseInt(item) == "number" && !Number.isNaN(parseInt(item))), valor: item });
			}
		}
	}
}

function ImprimirBuffer(Buffer) {
	var texto = "";
	for (item of Buffer) {
		texto += item.impreso;
	}
	return texto;
}