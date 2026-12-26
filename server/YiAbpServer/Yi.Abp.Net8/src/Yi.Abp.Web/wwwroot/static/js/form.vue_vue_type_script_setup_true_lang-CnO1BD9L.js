var __async = (__this, __arguments, generator) => {
  return new Promise((resolve, reject) => {
    var fulfilled = (value) => {
      try {
        step(generator.next(value));
      } catch (e2) {
        reject(e2);
      }
    };
    var rejected = (value) => {
      try {
        step(generator.throw(value));
      } catch (e2) {
        reject(e2);
      }
    };
    var step = (x) => x.done ? resolve(x.value) : Promise.resolve(x.value).then(fulfilled, rejected);
    step((generator = generator.apply(__this, __arguments)).next());
  });
};
import { d as L, q as v, v as k, r as s, o as f, h, i as t, b as e, g as i, f as p, c as P, Q as $, R as q, U as F, V as O, aN as B, T as M, __tla as __tla_0 } from "./index-DkIr0kWG.js";
import { D as z, __tla as __tla_1 } from "./service-Bmd-c84A.js";
let ee;
let __tla = Promise.all([
  (() => {
    try {
      return __tla_0;
    } catch (e2) {
    }
  })(),
  (() => {
    try {
      return __tla_1;
    } catch (e2) {
    }
  })()
]).then(() => __async(void 0, null, function* () {
  let I, K, G, H, X, j;
  I = p("div", {
    class: "text-xs text-gray-400 mt-1 leading-4"
  }, " \u683C\u5F0F\uFF1A2~64 \u4F4D\uFF0C\u4EC5\u652F\u6301\u5B57\u6BCD/\u6570\u5B57/_ . -\uFF08\u5DF2\u5B89\u88C5\u670D\u52A1\u4E0D\u53EF\u6539\u540D\uFF09 ", -1);
  K = p("div", {
    class: "text-xs text-gray-400 mb-3 pl-[115px]"
  }, [
    i(" \u9ED8\u8BA4\u5F00\u542F NSSM \u65E5\u5FD7\u8F6E\u8F6C\uFF0810MB\uFF09\uFF0C\u672A\u586B\u5199\u65F6\u81EA\u52A8\u843D\u76D8\u5230 "),
    p("code", {
      class: "font-mono"
    }, "<WorkDirectory>\\logs\\stdout.log"),
    i(" \u4E0E "),
    p("code", {
      class: "font-mono"
    }, "stderr.log"),
    i("\u3002 ")
  ], -1);
  G = {
    class: "w-full"
  };
  H = {
    class: "flex flex-wrap gap-2 mb-2"
  };
  X = {
    key: 0,
    class: "text-xs text-gray-400"
  };
  j = {
    class: "flex gap-2"
  };
  ee = L({
    __name: "form",
    props: {
      formInline: {},
      disableServiceName: {
        type: Boolean
      }
    },
    setup(S, { expose: w }) {
      const E = S, _ = v(), l = v(E.formInline), c = v(""), N = {
        serviceName: [
          {
            required: true,
            message: "\u8BF7\u8F93\u5165 Windows \u670D\u52A1\u540D",
            trigger: "blur"
          },
          {
            pattern: /^[A-Za-z0-9_.-]{2,64}$/,
            message: "\u4EC5\u5141\u8BB8\u5B57\u6BCD\u3001\u6570\u5B57\u3001\u4E0B\u5212\u7EBF(_)\u3001\u70B9(.)\u3001\u8FDE\u5B57\u7B26(-)\uFF0C\u957F\u5EA6 2~64 \u4F4D",
            trigger: "blur"
          }
        ],
        displayName: [
          {
            required: true,
            message: "\u8BF7\u8F93\u5165\u670D\u52A1\u5C55\u793A\u540D\u79F0",
            trigger: "blur"
          }
        ],
        workDirectory: [
          {
            required: true,
            message: "\u8BF7\u8F93\u5165\u5DE5\u4F5C\u76EE\u5F55\uFF08AppDirectory\uFF09",
            trigger: "blur"
          }
        ],
        executablePath: [
          {
            required: true,
            message: "\u8BF7\u8F93\u5165\u4E3B\u7A0B\u5E8F\u8DEF\u5F84",
            trigger: "blur"
          }
        ],
        stopTimeoutSeconds: [
          {
            required: true,
            message: "\u8BF7\u8F93\u5165\u505C\u670D\u8D85\u65F6\u79D2\u6570",
            trigger: "blur"
          },
          {
            type: "number",
            min: 1,
            max: 600,
            message: "\u505C\u670D\u8D85\u65F6\u8303\u56F4 1 ~ 600 \u79D2",
            trigger: "blur"
          }
        ],
        healthCheckSeconds: [
          {
            required: true,
            message: "\u8BF7\u8F93\u5165\u5065\u5EB7\u89C2\u5BDF\u79D2\u6570",
            trigger: "blur"
          },
          {
            type: "number",
            min: 1,
            max: 300,
            message: "\u5065\u5EB7\u89C2\u5BDF\u65F6\u95F4\u8303\u56F4 1 ~ 300 \u79D2",
            trigger: "blur"
          }
        ]
      }, R = k(() => `${(l.value.workDirectory || "<WorkDirectory>").replace(/[\\/]+$/, "")}\\logs\\stdout.log`), D = k(() => `${(l.value.workDirectory || "<WorkDirectory>").replace(/[\\/]+$/, "")}\\logs\\stderr.log`);
      function g() {
        const d = c.value.trim();
        d && (l.value.preservePatterns.includes(d) || l.value.preservePatterns.push(d), c.value = "");
      }
      function U(d) {
        l.value.preservePatterns = l.value.preservePatterns.filter((o) => o !== d);
      }
      function C() {
        l.value.preservePatterns = [
          ...z
        ];
      }
      function T() {
        return _.value;
      }
      return w({
        getRef: T
      }), (d, o) => {
        const u = s("el-input"), r = s("el-form-item"), n = s("el-col"), m = s("el-row"), b = s("el-divider"), W = s("el-tag"), V = s("el-button"), x = s("el-input-number"), y = s("el-switch"), A = s("el-form");
        return f(), h(A, {
          ref_key: "ruleFormRef",
          ref: _,
          model: l.value,
          rules: N,
          "label-width": "115px"
        }, {
          default: t(() => [
            e(m, {
              gutter: 16
            }, {
              default: t(() => [
                e(n, {
                  span: 12
                }, {
                  default: t(() => [
                    e(r, {
                      label: "\u670D\u52A1\u540D",
                      prop: "serviceName"
                    }, {
                      default: t(() => [
                        e(u, {
                          modelValue: l.value.serviceName,
                          "onUpdate:modelValue": o[0] || (o[0] = (a) => l.value.serviceName = a),
                          placeholder: "\u4F8B\u5982\uFF1AMyApp.Worker",
                          disabled: d.disableServiceName,
                          clearable: ""
                        }, null, 8, [
                          "modelValue",
                          "disabled"
                        ]),
                        I
                      ]),
                      _: 1
                    })
                  ]),
                  _: 1
                }),
                e(n, {
                  span: 12
                }, {
                  default: t(() => [
                    e(r, {
                      label: "\u5C55\u793A\u540D\u79F0",
                      prop: "displayName"
                    }, {
                      default: t(() => [
                        e(u, {
                          modelValue: l.value.displayName,
                          "onUpdate:modelValue": o[1] || (o[1] = (a) => l.value.displayName = a),
                          placeholder: "\u4F8B\u5982\uFF1A\u8BA2\u5355\u5904\u7406\u540E\u53F0\u670D\u52A1",
                          clearable: ""
                        }, null, 8, [
                          "modelValue"
                        ])
                      ]),
                      _: 1
                    })
                  ]),
                  _: 1
                })
              ]),
              _: 1
            }),
            e(m, {
              gutter: 16
            }, {
              default: t(() => [
                e(n, {
                  span: 12
                }, {
                  default: t(() => [
                    e(r, {
                      label: "\u5F53\u524D\u7248\u672C",
                      prop: "currentVersion"
                    }, {
                      default: t(() => [
                        e(u, {
                          modelValue: l.value.currentVersion,
                          "onUpdate:modelValue": o[2] || (o[2] = (a) => l.value.currentVersion = a),
                          placeholder: "\u4F8B\u5982\uFF1Av1.0.0\uFF08\u53EF\u9009\uFF09",
                          clearable: ""
                        }, null, 8, [
                          "modelValue"
                        ])
                      ]),
                      _: 1
                    })
                  ]),
                  _: 1
                }),
                e(n, {
                  span: 12
                }, {
                  default: t(() => [
                    e(r, {
                      label: "\u670D\u52A1\u63CF\u8FF0",
                      prop: "description"
                    }, {
                      default: t(() => [
                        e(u, {
                          modelValue: l.value.description,
                          "onUpdate:modelValue": o[3] || (o[3] = (a) => l.value.description = a),
                          placeholder: "\u7B80\u8FF0\u8BE5\u670D\u52A1\u804C\u8D23",
                          clearable: ""
                        }, null, 8, [
                          "modelValue"
                        ])
                      ]),
                      _: 1
                    })
                  ]),
                  _: 1
                })
              ]),
              _: 1
            }),
            e(b, {
              "content-position": "left"
            }, {
              default: t(() => [
                i("\u8FDB\u7A0B\u4E0E\u8DEF\u5F84\u914D\u7F6E")
              ]),
              _: 1
            }),
            e(r, {
              label: "\u5DE5\u4F5C\u76EE\u5F55",
              prop: "workDirectory"
            }, {
              default: t(() => [
                e(u, {
                  modelValue: l.value.workDirectory,
                  "onUpdate:modelValue": o[4] || (o[4] = (a) => l.value.workDirectory = a),
                  placeholder: "\u4F8B\u5982\uFF1AD:\\Services\\OrderWorker",
                  clearable: ""
                }, null, 8, [
                  "modelValue"
                ])
              ]),
              _: 1
            }),
            e(r, {
              label: "\u4E3B\u7A0B\u5E8F\u8DEF\u5F84",
              prop: "executablePath"
            }, {
              default: t(() => [
                e(u, {
                  modelValue: l.value.executablePath,
                  "onUpdate:modelValue": o[5] || (o[5] = (a) => l.value.executablePath = a),
                  placeholder: "\u7EDD\u5BF9\u8DEF\u5F84\u6216\u76F8\u5BF9\u5DE5\u4F5C\u76EE\u5F55\u8DEF\u5F84\uFF0C\u4F8B\u5982\uFF1AOrderWorker.exe \u6216 D:\\Services\\OrderWorker\\OrderWorker.exe",
                  clearable: ""
                }, null, 8, [
                  "modelValue"
                ])
              ]),
              _: 1
            }),
            e(r, {
              label: "\u542F\u52A8\u53C2\u6570",
              prop: "arguments"
            }, {
              default: t(() => [
                e(u, {
                  modelValue: l.value.arguments,
                  "onUpdate:modelValue": o[6] || (o[6] = (a) => l.value.arguments = a),
                  placeholder: "\u53EF\u9009\uFF0C\u4F8B\u5982\uFF1A--urls http://0.0.0.0:5000",
                  clearable: ""
                }, null, 8, [
                  "modelValue"
                ])
              ]),
              _: 1
            }),
            e(m, {
              gutter: 16
            }, {
              default: t(() => [
                e(n, {
                  span: 12
                }, {
                  default: t(() => [
                    e(r, {
                      label: "\u6807\u51C6\u8F93\u51FA\u65E5\u5FD7",
                      prop: "stdoutLogPath"
                    }, {
                      default: t(() => [
                        e(u, {
                          modelValue: l.value.stdoutLogPath,
                          "onUpdate:modelValue": o[7] || (o[7] = (a) => l.value.stdoutLogPath = a),
                          placeholder: `\u7559\u7A7A\u9ED8\u8BA4\uFF1A${R.value}`,
                          clearable: ""
                        }, null, 8, [
                          "modelValue",
                          "placeholder"
                        ])
                      ]),
                      _: 1
                    })
                  ]),
                  _: 1
                }),
                e(n, {
                  span: 12
                }, {
                  default: t(() => [
                    e(r, {
                      label: "\u6807\u51C6\u9519\u8BEF\u65E5\u5FD7",
                      prop: "stderrLogPath"
                    }, {
                      default: t(() => [
                        e(u, {
                          modelValue: l.value.stderrLogPath,
                          "onUpdate:modelValue": o[8] || (o[8] = (a) => l.value.stderrLogPath = a),
                          placeholder: `\u7559\u7A7A\u9ED8\u8BA4\uFF1A${D.value}`,
                          clearable: ""
                        }, null, 8, [
                          "modelValue",
                          "placeholder"
                        ])
                      ]),
                      _: 1
                    })
                  ]),
                  _: 1
                })
              ]),
              _: 1
            }),
            K,
            e(b, {
              "content-position": "left"
            }, {
              default: t(() => [
                i("\u5347\u7EA7\u4E0E\u76D1\u63A7\u7B56\u7565")
              ]),
              _: 1
            }),
            e(r, {
              label: "\u5347\u7EA7\u4FDD\u7559\u767D\u540D\u5355"
            }, {
              default: t(() => [
                p("div", G, [
                  p("div", H, [
                    (f(true), P($, null, q(l.value.preservePatterns, (a) => (f(), h(W, {
                      key: a,
                      closable: "",
                      onClose: (Z) => U(a)
                    }, {
                      default: t(() => [
                        i(F(a), 1)
                      ]),
                      _: 2
                    }, 1032, [
                      "onClose"
                    ]))), 128)),
                    l.value.preservePatterns.length ? O("", true) : (f(), P("span", X, " \u6682\u65E0\u4FDD\u7559\u89C4\u5219 "))
                  ]),
                  p("div", j, [
                    e(u, {
                      modelValue: c.value,
                      "onUpdate:modelValue": o[9] || (o[9] = (a) => c.value = a),
                      size: "small",
                      placeholder: "\u8F93\u5165\u901A\u914D\u8DEF\u5F84\uFF0C\u4F8B\u5982\uFF1Aconfig/*.json\uFF0C\u6309\u56DE\u8F66\u6DFB\u52A0",
                      onKeyup: B(M(g, [
                        "prevent"
                      ]), [
                        "enter"
                      ])
                    }, null, 8, [
                      "modelValue",
                      "onKeyup"
                    ]),
                    e(V, {
                      size: "small",
                      type: "primary",
                      plain: "",
                      onClick: g
                    }, {
                      default: t(() => [
                        i(" \u6DFB\u52A0 ")
                      ]),
                      _: 1
                    }),
                    e(V, {
                      size: "small",
                      plain: "",
                      onClick: C
                    }, {
                      default: t(() => [
                        i(" \u6062\u590D\u9ED8\u8BA4 ")
                      ]),
                      _: 1
                    })
                  ])
                ])
              ]),
              _: 1
            }),
            e(m, {
              gutter: 16
            }, {
              default: t(() => [
                e(n, {
                  span: 12
                }, {
                  default: t(() => [
                    e(r, {
                      label: "\u505C\u670D\u8D85\u65F6(\u79D2)",
                      prop: "stopTimeoutSeconds"
                    }, {
                      default: t(() => [
                        e(x, {
                          modelValue: l.value.stopTimeoutSeconds,
                          "onUpdate:modelValue": o[10] || (o[10] = (a) => l.value.stopTimeoutSeconds = a),
                          min: 1,
                          max: 600,
                          "controls-position": "right",
                          class: "!w-full"
                        }, null, 8, [
                          "modelValue"
                        ])
                      ]),
                      _: 1
                    })
                  ]),
                  _: 1
                }),
                e(n, {
                  span: 12
                }, {
                  default: t(() => [
                    e(r, {
                      label: "\u5065\u5EB7\u89C2\u5BDF(\u79D2)",
                      prop: "healthCheckSeconds"
                    }, {
                      default: t(() => [
                        e(x, {
                          modelValue: l.value.healthCheckSeconds,
                          "onUpdate:modelValue": o[11] || (o[11] = (a) => l.value.healthCheckSeconds = a),
                          min: 1,
                          max: 300,
                          "controls-position": "right",
                          class: "!w-full"
                        }, null, 8, [
                          "modelValue"
                        ])
                      ]),
                      _: 1
                    })
                  ]),
                  _: 1
                })
              ]),
              _: 1
            }),
            e(m, {
              gutter: 16
            }, {
              default: t(() => [
                e(n, {
                  span: 12
                }, {
                  default: t(() => [
                    e(r, {
                      label: "\u5931\u8D25\u81EA\u52A8\u56DE\u6EDA",
                      prop: "autoRollbackOnFail"
                    }, {
                      default: t(() => [
                        e(y, {
                          modelValue: l.value.autoRollbackOnFail,
                          "onUpdate:modelValue": o[12] || (o[12] = (a) => l.value.autoRollbackOnFail = a),
                          "inline-prompt": "",
                          "active-text": "\u5F00\u542F",
                          "inactive-text": "\u5173\u95ED"
                        }, null, 8, [
                          "modelValue"
                        ])
                      ]),
                      _: 1
                    })
                  ]),
                  _: 1
                }),
                e(n, {
                  span: 12
                }, {
                  default: t(() => [
                    e(r, {
                      label: "\u542F\u7528\u5DE1\u68C0\u76D1\u63A7",
                      prop: "monitorEnabled"
                    }, {
                      default: t(() => [
                        e(y, {
                          modelValue: l.value.monitorEnabled,
                          "onUpdate:modelValue": o[13] || (o[13] = (a) => l.value.monitorEnabled = a),
                          "inline-prompt": "",
                          "active-text": "\u5F00\u542F",
                          "inactive-text": "\u5173\u95ED"
                        }, null, 8, [
                          "modelValue"
                        ])
                      ]),
                      _: 1
                    })
                  ]),
                  _: 1
                })
              ]),
              _: 1
            })
          ]),
          _: 1
        }, 8, [
          "model"
        ]);
      };
    }
  });
}));
export {
  ee as _,
  __tla
};
